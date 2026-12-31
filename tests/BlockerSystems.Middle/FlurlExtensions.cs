using System.Text.Json;
using System.Text.Json.Serialization;
using Flurl.Http;
using Flurl.Http.Configuration;
using BlockerSystems.Middle.Flurl;

namespace BlockerSystems.Middle;

public static class FlurlExtensions
{
    public static IServiceCollection ConfigureHttpClients(this IServiceCollection services)
    {
        services.AddSingleton(sp => new FlurlClientCache()
            .WithDefaults(builder =>
            {
                builder.EventHandlers.Add((FlurlEventType.BeforeCall
                    , new BeforeCallHandler(sp.GetRequiredService<ILogger<BeforeCallHandler>>()
                        , sp.GetRequiredService<IHostEnvironment>())));
                builder.EventHandlers.Add((FlurlEventType.AfterCall
                    , new AfterCallHandler(sp.GetRequiredService<ILogger<AfterCallHandler>>()
                        , sp.GetRequiredService<IHostEnvironment>())));
                builder.EventHandlers.Add((FlurlEventType.OnRedirect
                    , new RedirectCallHandler(sp.GetRequiredService<ILogger<RedirectCallHandler>>()
                        , sp.GetRequiredService<IHostEnvironment>())));
                builder.EventHandlers.Add((FlurlEventType.OnError
                    , new ErrorCallHandler(sp.GetRequiredService<ILogger<ErrorCallHandler>>()
                        , sp.GetRequiredService<IHostEnvironment>())));
                builder.WithHeader("Username", "PDFGenerator");
                builder.ConfigureInnerHandler(config =>
                {
                    if (!true) return;
                    config.ClientCertificateOptions = ClientCertificateOption.Manual;
                    config.ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true;
                });

                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };

                options.Converters.Add(new JsonStringEnumConverter());
                // options.Converters.Add(new DateOnlyJsonConverter());
                // options.Converters.Add(new TimeOnlyJsonConverter());
                builder.Settings.JsonSerializer = new DefaultJsonSerializer(options);
            })
        );

        return services;
    }
}
