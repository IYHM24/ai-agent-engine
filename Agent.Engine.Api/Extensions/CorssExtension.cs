
namespace Agent.Engine.Api.Extensions;

public enum PolicyCorssList
{
   WhiteList = 1
}



/// <summary>
/// Extension dedicada a la configuracion de CORSS
/// </summary>
public static class CorssExtension
{
    private static string[] white_list_corss = { 
        "http://localhost:5173" 
    };

    public static IServiceCollection AddCorssConfiguration(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {

        // 2. Registrar el servicio de CORS
        services.AddCors(options =>
        {
            options.AddPolicy(
                name: PolicyCorssList.WhiteList.ToString(), 
                policy =>
                {
                    policy.WithOrigins(
                       white_list_corss
                    ).AllowAnyHeader()
                     .AllowAnyMethod()
                     .AllowCredentials();
                }
            );
        });

        return services;
    }
}
