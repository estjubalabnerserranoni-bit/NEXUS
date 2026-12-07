namespace NexusIris.Protocol;

public sealed class IrisRequest
{
    public string Command { get; set; } = "";
}

public sealed class IrisResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = "";
    public string State { get; set; } = "";
    public bool Disconnect { get; set; }
}
