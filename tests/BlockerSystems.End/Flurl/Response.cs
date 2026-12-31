using Flurl.Http;
using Flurl.Util;

namespace BlockerSystems.End.Flurl;

public class Response : IFlurlResponse
{
    private readonly IFlurlResponse _response;

    public Response(IFlurlResponse response)
    {
        _response = response;
    }

    public void Dispose()
    {
        _response.Dispose();
    }

    public async Task<T> GetJsonAsync<T>()
    {
        return await _response.GetJsonAsync<T>();
    }

    public async Task<string> GetStringAsync()
    {
        return await _response.GetStringAsync();
    }

    public async Task<Stream> GetStreamAsync()
    {
        return await _response.GetStreamAsync();
    }

    public async Task<byte[]> GetBytesAsync()
    {
        return await _response.GetBytesAsync();
    }

    public IReadOnlyNameValueList<string> Headers { get; set; }
    public IReadOnlyList<FlurlCookie> Cookies { get; set; }
    public HttpResponseMessage ResponseMessage { get; set; }
    public int StatusCode { get; set; }
}
