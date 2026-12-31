namespace SenseHatServer.Devices;

using System.Buffers;

public sealed class SenseHatMovieTests
{
    [Fact]
    public async Task NewMovieIsBlank()
    {
        // Arrange
        var used = ArrayPool<byte>.Shared.Rent(8 + (255 * 255 * 2) + 4);
        Array.Fill<byte>(used, 0xFF);
        ArrayPool<byte>.Shared.Return(used);

        // Act
        using var movie = new SenseHatMovie(255, 255, 1);
        using var stream = new MemoryStream();
        await movie.SaveAsync(stream, TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal([.. MovieData.CreateHeader(1, 255, 255), .. new byte[(255 * 255 * 2) + 4]], stream.ToArray());
    }
}
