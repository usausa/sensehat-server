namespace SenseHatServer;

using System.Net;
using System.Net.Http.Json;

public sealed class EndpointTests
{
    //--------------------------------------------------------------------------------
    // Play
    //--------------------------------------------------------------------------------

    [Fact]
    public async Task PathOutsideRootIsBadRequest()
    {
        Assert.SkipUnless(OperatingSystem.IsWindows(), "The backslash is a separator only on Windows.");

        // Arrange
        await using var application = new SenseHatApplication();

        // Act
        var (status, _) = await PostAsync(application, "/play/..%5Cdevice");

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, status);
    }

    [Theory]
    [InlineData(4, 4)]
    [InlineData(16, 16)]
    [InlineData(4, 16)]
    public async Task MovieOfOtherSizeIsUnprocessable(byte width, byte height)
    {
        // Arrange
        await using var application = new SenseHatApplication();
        application.AddMovie("movie.dat", MovieData.Create(width, height, 0));

        // Act
        var (status, message) = await PostAsync(application, "/play/movie.dat");

        // Assert
        Assert.Equal(HttpStatusCode.UnprocessableEntity, status);
        Assert.Contains($"size=[{width}x{height}]", message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task TruncatedMovieIsUnprocessable()
    {
        // Arrange
        await using var application = new SenseHatApplication();
        application.AddMovie("movie.dat", MovieData.Create(8, 8, 0, 0)[..^1]);

        // Act
        var (status, _) = await PostAsync(application, "/play/movie.dat");

        // Assert
        Assert.Equal(HttpStatusCode.UnprocessableEntity, status);
    }

    [Fact]
    public async Task TooLargeMovieIsUnprocessable()
    {
        // Arrange
        await using var application = new SenseHatApplication();
        application.AddMovie("movie.dat", MovieData.CreateHeader(Int32.MaxValue, 8, 8));

        // Act
        var (status, _) = await PostAsync(application, "/play/movie.dat");

        // Assert
        Assert.Equal(HttpStatusCode.UnprocessableEntity, status);
    }

    //--------------------------------------------------------------------------------
    // Show
    //--------------------------------------------------------------------------------

    [Fact]
    public async Task InvalidColorIsBadRequest()
    {
        // Arrange
        await using var application = new SenseHatApplication();
        string?[]?[] values = [["#FF0000"], ["#00FF00", null, "red"]];

        // Act
        var (status, message) = await PostAsync(application, "/show", values);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, status);
        Assert.Contains("row=[1], column=[2]", message, StringComparison.Ordinal);
    }

    //--------------------------------------------------------------------------------
    // Startup
    //--------------------------------------------------------------------------------

    [Fact]
    public async Task MissingDeviceStopsStart()
    {
        // Arrange
        await using var application = new SenseHatApplication(device: false);

        // Act & Assert
        Assert.Throws<FileNotFoundException>(application.CreateClient);
    }

    private static async Task<(HttpStatusCode Status, string Message)> PostAsync(SenseHatApplication application, string path, string?[]?[]? values = null)
    {
        using var client = application.CreateClient();
        using var content = values is null ? null : JsonContent.Create(values);
        using var response = await client.PostAsync(new Uri(path, UriKind.Relative), content, TestContext.Current.CancellationToken);
        return (response.StatusCode, await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
    }
}
