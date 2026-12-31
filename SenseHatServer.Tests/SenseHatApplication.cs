namespace SenseHatServer;

using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;

using SenseHatServer.Services;

internal sealed class SenseHatApplication : WebApplicationFactory<Program>
{
    private readonly string directory = Directory.CreateTempSubdirectory("SenseHatServer").FullName;

    private string DevicePath => Path.Combine(directory, "device");

    private string StoragePath => Path.Combine(directory, "data");

    public SenseHatApplication(bool device = true)
    {
        Directory.CreateDirectory(StoragePath);
        if (device)
        {
            File.WriteAllBytes(DevicePath, []);
        }
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Production");
        builder.UseSetting("SenseHat:Device", DevicePath);
        builder.UseSetting("Storage:Root", StoragePath);
    }

    public override async ValueTask DisposeAsync()
    {
        if (File.Exists(DevicePath))
        {
            await Services.GetRequiredService<SenseHatService>().DisposeAsync();
        }

        await base.DisposeAsync();
        Directory.Delete(directory, true);
    }

    public void AddMovie(string name, byte[] data) => File.WriteAllBytes(Path.Combine(StoragePath, name), data);
}
