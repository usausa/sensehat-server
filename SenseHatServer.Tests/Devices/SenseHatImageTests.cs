namespace SenseHatServer.Devices;

public sealed class SenseHatImageTests
{
    [Fact]
    public async Task ImageIsLoadedFromPartialReads()
    {
        // Arrange
        var data = Enumerable.Range(0, 8 * 8 * 2).Select(static x => (byte)x).ToArray();
        await using var source = new PartialStream(data);

        // Act
        using var image = await SenseHatImage.LoadAsync(source, 8, 8, TestContext.Current.CancellationToken);
        using var stream = new MemoryStream();
        await image.SaveAsync(stream, TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal(data, stream.ToArray());
    }
}
