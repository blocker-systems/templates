using FluentResults;
using Flurl.Http;
using Flurl.Http.Configuration;
using BlockerSystems.Results.Extensions;
using BlockerSystems.Start.Services.Models;

namespace BlockerSystems.Start.Services;

public class DemoSvc : IDemoSvc
{
    private readonly IFlurlClient _client;

    public DemoSvc()
    {
        _client = new FlurlClientBuilder("https://localhost:7235")
            .ConfigureInnerHandler(config =>
            {
                config.ClientCertificateOptions = ClientCertificateOption.Manual;
                config.ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true;
            })
            .Build();
    }

    public async Task<Result<IDemo>> GetDemoAsync(string? error = null)
    {
        try
        {
            var result = await _client
                .Request("middle")
                .SetQueryParam("error", error)
                .GetJsonAsync<Demo>();

            return result;
        }
        catch (Exception x)
        {
            return await x.ToResult<IDemo>();
        }
    }
}
