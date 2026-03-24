using Microsoft.OpenApi.Models;

namespace MarinaHarborOps.API.Extensions;

/// <summary>
/// Extension methods for Swagger/OpenAPI configuration.
/// </summary>
public static class SwaggerExtensions
{
    /// <summary>
    /// Configures Swagger with OpenAPI 3.0 support and JWT Bearer authentication.
    /// </summary>
    public static IServiceCollection AddSwaggerDocumentation(this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();
        
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "Marina Harbor Operations API",
                Version = "v1",
                Description = "API for managing marina harbor operations including bookings, services, and technical support.\n\n" +
                              "## Authentication\n" +
                              "Most endpoints require JWT Bearer token authentication. Use the `/api/auth/login` endpoint to obtain a token.\n\n" +
                              "## Roles\n" +
                              "- **Admin**: Full access to all endpoints\n" +
                              "- **Operator**: Can approve bookings, assign technical teams\n" +
                              "- **Owner**: Can manage their own boats, bookings, and service requests\n" +
                              "- **TechnicalTeam**: Can view and complete assigned technical requests",
                Contact = new OpenApiContact
                {
                    Name = "Marina Harbor Operations",
                    Email = "support@marinaharbor.com"
                },
                License = new OpenApiLicense
                {
                    Name = "MIT License",
                    Url = new Uri("https://opensource.org/licenses/MIT")
                }
            });

            // JWT Bearer Authentication
            options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Name = "Authorization",
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                In = ParameterLocation.Header,
                Description = "Enter your JWT token in the format: {your_token}\n\n" +
                              "Example: eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
            });

            options.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        }
                    },
                    Array.Empty<string>()
                }
            });

            // Include XML comments if available
            var xmlFiles = Directory.GetFiles(AppContext.BaseDirectory, "*.xml", SearchOption.TopDirectoryOnly);
            foreach (var xmlFile in xmlFiles)
            {
                options.IncludeXmlComments(xmlFile, includeControllerXmlComments: true);
            }

            // Use full controller names as tags
            options.TagActionsBy(api => new[] { api.GroupName ?? api.ActionDescriptor.RouteValues["controller"] });
            options.DocInclusionPredicate((_, _) => true);
        });

        return services;
    }

    /// <summary>
    /// Configures Swagger UI middleware.
    /// </summary>
    public static IApplicationBuilder UseSwaggerDocumentation(this IApplicationBuilder app)
    {
        app.UseSwagger();

        app.UseSwaggerUI(options =>
        {
            options.SwaggerEndpoint("/swagger/v1/swagger.json", "Marina Harbor Operations API v1");
            options.RoutePrefix = "swagger";
            options.DocumentTitle = "Marina Harbor Operations API";
            options.DisplayRequestDuration();
            options.EnableDeepLinking();
            options.EnableFilter();
            options.ShowExtensions();
        });

        return app;
    }
}
