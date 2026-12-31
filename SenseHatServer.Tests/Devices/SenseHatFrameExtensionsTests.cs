namespace SenseHatServer.Devices;

public sealed class SenseHatFrameExtensionsTests
{
    [Theory]
    [InlineData(6, 7, 2, 1, 2)]
    [InlineData(6, 7, 255, 255, 2)]
    [InlineData(8, 8, 255, 255, 0)]
    [InlineData(0, 0, 255, 255, 64)]
    public async Task FillStopsAtFrameEdge(byte left, byte top, byte width, byte height, int expected)
    {
        // Arrange
        using var movie = new SenseHatMovie(8, 8, 2);

        // Act
        movie.GetFrame(0).Fill(left, top, width, height, new SenseHatColor(255, 255, 255));

        // Assert
        using var stream = new MemoryStream();
        await movie.SaveAsync(stream, TestContext.Current.CancellationToken);
        Assert.Equal(expected * 2, stream.ToArray().Skip(8).Count(static x => x == 0xFF));
    }
}
