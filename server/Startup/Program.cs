using Api.Rest;
using Application;
using Application.Interfaces;
using Application.Models.Constants;
using Infrastructure.Keycloak;
using Infrastructure.PostGres;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using NSwag.Generation;
using Startup.Documentation;

namespace Startup;

public class Program
{
    public static async Task Main()
    {

        var builder = WebApplication.CreateBuilder();
        ConfigureServices(builder.Services, builder.Configuration);
        ConfigureOIDCServices(builder.Services, builder.Configuration);
        var app = builder.Build();
        await ConfigureMiddleware(app);
        app.UseAuthorization();
        await app.RunAsync();
    }

    public static void ConfigureServices(IServiceCollection services, IConfiguration configuration)
    {
        services.AddAppOptions(configuration);
        services.RegisterApplicationServices();
        services.AddSingleton(new KeycloakAdminOptions(
            configuration["OpenIDConnectSettings:Authority"],
            configuration["OpenIDConnectSettings:ClientId"],
            configuration["KeycloakAdmin:ClientId"] ?? "auth04-role-manager",
            configuration["KeycloakAdmin:ClientSecret"]));
        services.AddHttpClient<IKeycloakAdminClient, KeycloakAdminClient>(client =>
            client.Timeout = TimeSpan.FromSeconds(15))
            .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
            {
                AllowAutoRedirect = false,
                UseCookies = false
            });
        services.AddDataSourceAndRepositories(configuration["FindingEncryption:Key"]);
        services.RegisterRestApiServices();
        services.AddOpenApiDocument();
    }
    
    public static void ConfigureOIDCServices(IServiceCollection services, IConfiguration configuration)
    {
        services.AddAuthentication(options =>
        {
            options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = OpenIdConnectDefaults.AuthenticationScheme;
        })
        .AddCookie()
        .AddOpenIdConnect(options =>
        {
            var oidcConfig = configuration.GetSection("OpenIDConnectSettings");
            
            options.Authority = oidcConfig["Authority"];
            options.ClientId = oidcConfig["ClientId"];
            options.ClientSecret = oidcConfig["ClientSecret"];
            options.CallbackPath = oidcConfig["CallbackPath"];
            options.RequireHttpsMetadata = false;
            
            
            options.Scope.Clear();
            options.Scope.Add("openid");
            options.Scope.Add("profile");
            options.Scope.Add("email");
            
            options.TokenValidationParameters.NameClaimType = "name";
            options.TokenValidationParameters.RoleClaimType = "app_roles";

            options.NonceCookie.SecurePolicy = CookieSecurePolicy.Always;
            options.CorrelationCookie.SecurePolicy = CookieSecurePolicy.Always;
            options.SignInScheme =
                CookieAuthenticationDefaults.AuthenticationScheme;
            options.GetClaimsFromUserInfoEndpoint = true;
            options.AuthenticationMethod =
                OpenIdConnectRedirectBehavior.RedirectGet;
            options.UsePkce = true;
            
            options.ResponseType = OpenIdConnectResponseType.Code;
            options.SaveTokens = true;
        });
        
        ConfigurePolicies(services);
    }

    public static async Task ConfigureMiddleware(WebApplication app)
    {
        var appOptions = app.Services.GetRequiredService<IOptionsMonitor<AppOptions>>().CurrentValue;

        using (var scope = app.Services.CreateScope())
        {
            if (appOptions.Seed)
                await scope.ServiceProvider.GetRequiredService<Seeder>().Seed();
        }


        app.Urls.Clear();
        app.Urls.Add($"http://0.0.0.0:{appOptions.REST_PORT}");
        
        app.ConfigureRestApi();
        
        app.MapGet("Acceptance", () => "Accepted");
        
        app.UseOpenApi(conf => { conf.Path = "openapi/v1.json"; });
        
        app.UseSwaggerUi(settings =>
        {
            settings.Path = "/swagger";
            settings.DocumentPath = "/openapi/v1.json";
        });

        var document = await app.Services.GetRequiredService<IOpenApiDocumentGenerator>().GenerateAsync("v1");
        var json = document.ToJson();
        await File.WriteAllTextAsync("openapi.json", json);
        
        app.GenerateTypeScriptClient("/../../client/src/generated-client.ts").GetAwaiter().GetResult();
    }

    public static void ConfigurePolicies(IServiceCollection services)
    {
        services.AddAuthorization(options =>
        {
            options.AddPolicy(PolicyConstants.CanViewFindings, policy =>
                policy.RequireAuthenticatedUser()
                    .RequireRole(
                        RoleConstants.Analyst,
                        RoleConstants.Developer,
                        RoleConstants.PM,
                        RoleConstants.Auditor));

            options.AddPolicy(PolicyConstants.CanCreateFindings, policy =>
                policy.RequireAuthenticatedUser()
                    .RequireRole(RoleConstants.Analyst, RoleConstants.PM));

            options.AddPolicy(PolicyConstants.CanUpdateFindings, policy =>
                policy.RequireAuthenticatedUser()
                    .RequireRole(
                        RoleConstants.Analyst,
                        RoleConstants.Developer,
                        RoleConstants.PM));

            options.AddPolicy(PolicyConstants.CanAssignFindings, policy =>
                policy.RequireAuthenticatedUser()
                    .RequireRole(RoleConstants.Analyst, RoleConstants.PM));

            options.AddPolicy(PolicyConstants.CanSetSlaTargets, policy =>
                policy.RequireAuthenticatedUser()
                    .RequireRole(RoleConstants.PM));

            options.AddPolicy(PolicyConstants.CanManageUserRoles, policy =>
                policy.RequireAuthenticatedUser()
                    .RequireRole(RoleConstants.PM));
            
            options.AddPolicy(PolicyConstants.CanViewAuditLog, policy =>
                policy.RequireAuthenticatedUser()
                    .RequireRole(RoleConstants.PM, RoleConstants.Auditor));
            
        });
        
        
    }
}
