namespace SenseHatServer.Devices;

public static class SenseHatFrameExtensions
{
    public static void Fill(this SenseHatFrame frame, byte left, byte top, byte width, byte height, SenseHatColor color)
    {
        var right = Math.Min(left + width, frame.Width);
        var bottom = Math.Min(top + height, frame.Height);
        for (int y = top; y < bottom; y++)
        {
            for (int x = left; x < right; x++)
            {
                frame.SetPixel((byte)x, (byte)y, color);
            }
        }
    }
}
