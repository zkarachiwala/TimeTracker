using System.Reflection;
using MudBlazor.Services;
using TimeTracker.Web;
using Mapster;
using Microsoft.AspNetCore.Identity;
using Scalar.AspNetCore;
using Serilog;
using TimeTracker.Web.Data;
using TimeTracker.Web.Features.Admin;
using TimeTracker.Web.Features.Auth;
using TimeTracker.Web.Features.Clients;
using TimeTracker.Web.Features.Projects;
using TimeTracker.Web.Features.TimeEntries;
using TimeTracker.Web.Infrastructure;
using TimeTracker.Web.Shared;
using TimeTracker.Shared.Entities;
using TimeTracker.Client.Features.Timer;
using TimeTracker.Client.Shared;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((context, services, config) =>
    config
        .ReadFrom.Configuration(context.Configuration)
        .ReadFrom.Services(services)
        .Enrich.FromLogContext());

var timeTrackerConnection = ConnectionStringBuilder.Build(builder.Configuration, builder.Environment.IsDevelopment(), "TimeTrackerConnection", "DbUser", "DbPassword");
var identityConnection = ConnectionStringBuilder.Build(builder.Configuration, builder.Environment.IsDevelopment(), "IdentityConnection", "DbUser", "DbPassword");

builder.Services.AddMudServices();
builder.Services.AddRazorComponents()
    .AddInteractiveWebAssemblyComponents()
    .AddAuthenticationStateSerialization();
builder.Services.AddOpenApi();
builder.Services.AddControllers();

builder.Services.AddSingleton<UserSessionContextInterceptor>();
builder.Services.AddDbContextFactory<TimeTrackerDataContext>((sp, o) =>
{
    o.UseSqlServer(timeTrackerConnection, SqlServerRetryPolicy.Apply);
    o.AddInterceptors(sp.GetRequiredService<UserSessionContextInterceptor>());
});
builder.Services.AddDbContext<IdentityDataContext>(o => o.UseSqlServer(identityConnection, SqlServerRetryPolicy.Apply));

builder.Services.AddApplicationAuth(builder.Configuration);
builder.Services.AddApplicationRateLimiting(builder.Configuration);
builder.Services.AddApplicationHealthChecks();

builder.Services.AddProblemDetails();
builder.Services.AddHttpContextAccessor();

// Satisfies DI for SSR prerender — WASM components guard actual calls with IsBrowser()
builder.Services.AddScoped(sp =>
{
    var ctx = sp.GetRequiredService<IHttpContextAccessor>().HttpContext;
    var baseUri = ctx is not null
        ? new Uri($"{ctx.Request.Scheme}://{ctx.Request.Host}/")
        : new Uri("https://localhost:7006/");
    return new HttpClient { BaseAddress = baseUri };
});

builder.Services.AddScoped<IUserContextService, UserContextService>();
builder.Services.AddScoped<ITimeEntryService, TimeEntryService>();
builder.Services.AddScoped<ITimeEntryQueryService, TimeEntryService>();
builder.Services.AddScoped<IProjectService, ProjectService>();
builder.Services.AddScoped<IClientService, ClientService>();
builder.Services.AddSingleton<IAwardRateResolver, AwardRateResolver>();
builder.Services.AddScoped<IExternalLoginService, ExternalLoginService>();
builder.Services.AddScoped<TimeTracker.Contracts.Features.Admin.IUserManagementService, UserManagementService>();

// TimerPage (TimeTracker.Client) injects ILocalStore/PendingTimerSync and is SSR-prerendered on
// the server before WASM hydrates. DI must be able to resolve them here even though the local
// storage calls are never actually made server-side — TimerPage guards those calls with
// OperatingSystem.IsBrowser().
builder.Services.AddScoped<ILocalStore, LocalStore>();
builder.Services.AddScoped<PendingTimerSync>();

var app = builder.Build();

TypeAdapterConfig.GlobalSettings.Scan(Assembly.GetExecutingAssembly());

using (var scope = app.Services.CreateScope())
{
    var ctxFactory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<TimeTrackerDataContext>>();
    await using var appCtx = await ctxFactory.CreateDbContextAsync();
    var identityCtx = scope.ServiceProvider.GetRequiredService<IdentityDataContext>();

    var pendingAppMigrations = await appCtx.Database.GetPendingMigrationsAsync();
    var pendingIdentityMigrations = await identityCtx.Database.GetPendingMigrationsAsync();
    if (pendingAppMigrations.Any() || pendingIdentityMigrations.Any())
    {
        throw new InvalidOperationException(
            "Pending EF Core migrations detected " +
            $"(TimeTrackerDataContext: [{string.Join(", ", pendingAppMigrations)}], " +
            $"IdentityDataContext: [{string.Join(", ", pendingIdentityMigrations)}]). " +
            "Migrations must be applied via the deploy pipeline's migrate job before startup. " +
            "Refusing to boot on a stale schema.");
    }

    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    if (!await roleManager.RoleExistsAsync("Admin"))
        await roleManager.CreateAsync(new IdentityRole("Admin"));

    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();
    if (!await userManager.Users.AnyAsync())
    {
        var adminEmail = app.Configuration["Authentication:AdminEmail"];
        if (!string.IsNullOrEmpty(adminEmail))
        {
            var adminUser = new User { UserName = adminEmail, Email = adminEmail, EmailConfirmed = true };
            var createResult = await userManager.CreateAsync(adminUser);
            if (createResult.Succeeded)
                await userManager.AddToRoleAsync(adminUser, "Admin");
        }
    }
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
    app.MapDevEndpoints();
}

app.UseExceptionHandler();
app.UseMiddleware<DatabaseWarmupMiddleware>();
app.UseHsts();
app.UseHttpsRedirection();
app.UseMiddleware<SecurityHeadersMiddleware>();
app.UseStaticFiles();
app.UseSerilogRequestLogging();
app.UseAntiforgery();

app.UseAuthentication();
app.UseAuthorization();
app.UseRateLimiter();

app.MapStaticAssets();

app.MapRazorComponents<App>()
    .AddInteractiveWebAssemblyRenderMode()
    .AddAdditionalAssemblies(typeof(TimeTracker.Client.Features.Timer.Pages.TimerPage).Assembly);

app.MapApplicationHealthChecks();
app.MapControllers();
app.MapTimeEntryEndpoints();
app.MapProjectEndpoints();
app.MapClientEndpoints();
app.MapAuthEndpoints();
app.MapAdminEndpoints();


app.Run();
