namespace SenseHatServer.Services;

using SenseHatServer.Devices;

public sealed class SenseHatServiceOptions
{
    public string Device { get; set; } = default!;

    public byte Width { get; set; }

    public byte Height { get; set; }
}

public sealed partial class SenseHatService : IDisposable, IAsyncDisposable
{
    private readonly Lock sync = new();

    private readonly ILogger<SenseHatService> logger;

    private readonly Stream device;

    private readonly SenseHatImage clearImage;

    private CancellationTokenSource? lastTokenSource;

    private Task lastRequest = Task.CompletedTask;

    private bool disposed;

    public byte Width => clearImage.Width;

    public byte Height => clearImage.Height;

    public SenseHatService(SenseHatServiceOptions options, ILogger<SenseHatService> logger)
    {
        this.logger = logger;
        device = new FileStream(options.Device, FileMode.Open, FileAccess.Write, FileShare.None, 0);
        clearImage = new SenseHatImage(options.Width, options.Height);
    }

    public void Dispose()
    {
        Task request;
        lock (sync)
        {
            if (disposed)
            {
                return;
            }

            disposed = true;
            CancelInternal();
            request = lastRequest;
        }

        request.Wait();

        clearImage.Dispose();
        device.Dispose();
    }

    public async ValueTask DisposeAsync()
    {
        Task request;
        lock (sync)
        {
            if (disposed)
            {
                return;
            }

            disposed = true;
            CancelInternal();
            request = lastRequest;
        }

        await request.ConfigureAwait(false);

        clearImage.Dispose();
        await device.DisposeAsync().ConfigureAwait(false);
    }

    public void Cancel()
    {
        lock (sync)
        {
            CancelInternal();
        }
    }

    private void CancelInternal()
    {
        if (lastTokenSource is not null)
        {
            lastTokenSource.Cancel();
            lastTokenSource.Dispose();
            lastTokenSource = null;
        }
    }

    public void Clear() => RunOnWorker(cancel => clearImage.ShowAsync(device, cancel));

    public void Show(SenseHatImage image) => RunOnWorker(cancel => image.ShowAsync(device, cancel), image);

    public void Play(SenseHatMovie movie) => RunOnWorker(cancel => movie.PlayAsync(device, cancel), movie);

    private void RunOnWorker(Func<CancellationToken, ValueTask> func, IDisposable? resource = null)
    {
        lock (sync)
        {
            CancelInternal();

            var cts = new CancellationTokenSource();
            lastTokenSource = cts;
            lastRequest = RunAsync(lastRequest, func, resource, cts.Token);
        }
    }

    private async Task RunAsync(Task previous, Func<CancellationToken, ValueTask> func, IDisposable? resource, CancellationToken cancel)
    {
        await previous.ConfigureAwait(ConfigureAwaitOptions.ForceYielding);

        try
        {
            cancel.ThrowIfCancellationRequested();
            await func(cancel).ConfigureAwait(false);
        }
        catch (OperationCanceledException)
        {
        }
#pragma warning disable CA1031
        catch (Exception ex)
#pragma warning restore CA1031
        {
            ErrorWorkerFailed(ex);
        }
        finally
        {
            resource?.Dispose();
        }
    }

    [LoggerMessage(Level = LogLevel.Error, Message = "Sense HAT worker failed.")]
    private partial void ErrorWorkerFailed(Exception exception);
}
