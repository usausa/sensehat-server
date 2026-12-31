namespace SenseHatServer;

using System.Buffers.Binary;

internal static class MovieData
{
    public static byte[] Create(byte width, byte height, params int[] waits)
    {
        var frameSize = (width * height * 2) + 4;
        var data = new byte[8 + (frameSize * waits.Length)];
        BinaryPrimitives.WriteInt32LittleEndian(data, waits.Length);
        data[4] = width;
        data[5] = height;
        for (var i = 0; i < waits.Length; i++)
        {
            var frame = data.AsSpan(8 + (frameSize * i), frameSize);
            frame.Fill((byte)(i + 1));
            BinaryPrimitives.WriteInt32LittleEndian(frame[^4..], waits[i]);
        }

        return data;
    }

    public static byte[] CreateHeader(int frame, byte width, byte height)
    {
        var data = new byte[8];
        BinaryPrimitives.WriteInt32LittleEndian(data, frame);
        data[4] = width;
        data[5] = height;
        return data;
    }
}
