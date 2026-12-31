using FluentResults;
using Flurl.Http;
using Flurl.Http.Configuration;
using BlockerSystems.Middle.Services.Models;
using BlockerSystems.Results.Extensions;

namespace BlockerSystems.Middle.Services;

public class MiddleSvc : IMiddleSvc
{
    private readonly IFlurlClient _client;

    public MiddleSvc()
    {
        _client = new FlurlClientBuilder("https://localhost:7041")
            .ConfigureInnerHandler(config =>
            {
                config.ClientCertificateOptions = ClientCertificateOption.Manual;
                config.ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true;
            })
            .Build();
    }

    public async Task<Result<IMiddle>> GetEndAsync(string? error = null)
    {
        try
        {
            var result = await _client
                .Request("end")
                .SetQueryParam("error", error)
                .GetJsonAsync<Models.Middle>();

            return result;
        }
        catch (Exception x)
        {
            return await x.ToResult<IMiddle>();
        }
    }
}
