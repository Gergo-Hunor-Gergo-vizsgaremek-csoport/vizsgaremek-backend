namespace VizsgaremekBackend.Data;

public class SeaweedFsOptions
{
    public string ServiceUrl { get; set; } = "";
    public string AccessKey { get; set; } = "";
    public string SecretKey { get; set; } = "";
    public string Bucket { get; set; } = "";
    
    public string? SocketPath { get; set; } = null;
}