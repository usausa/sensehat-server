namespace SenseHatServer.Devices;

internal sealed class PartialStream : MemoryStream
{
    public PartialStream(byte[] data)
        : base(data)
    {
    }

    public override ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default) =>
        base.ReadAsync(buffer[..Math.Min(buffer.Length, 3)], cancellationToken);
}
