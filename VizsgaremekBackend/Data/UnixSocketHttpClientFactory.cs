using System.Net.Sockets;
using Amazon.Runtime;

namespace VizsgaremekBackend.Data;

public sealed class UnixSocketHttpClientFactory(string path) : HttpClientFactory
{
    public override HttpClient CreateHttpClient(IClientConfig clientConfig)
    {
        SocketsHttpHandler handler = new()
        {
            ConnectCallback = async (_, ct) =>
            {
                Socket socket = new(AddressFamily.Unix, SocketType.Stream, ProtocolType.Unspecified);
                try
                {
                    await socket.ConnectAsync(new UnixDomainSocketEndPoint(path), ct);
                    return new NetworkStream(socket, true);
                }
                catch
                {
                    socket.Dispose();
                    throw;
                }
            },
        };
        return new HttpClient(handler);
    }

    // The SDK caches clients by config; this keeps one per socket path
    public override string GetConfigUniqueString(IClientConfig clientConfig) => path;
}