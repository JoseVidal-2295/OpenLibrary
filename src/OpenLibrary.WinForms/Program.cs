using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using OpenLibrary.Core;
using OpenLibrary.WinForms.Common;
using OpenLibrary.WinForms.Forms;

namespace OpenLibrary.WinForms;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        using var host = Host.CreateDefaultBuilder()
            .UseContentRoot(AppContext.BaseDirectory)
            .ConfigureServices(services =>
            {
                services.AddOpenLibrary();
                services.AddSingleton<BookLookupForm>();
            })
            .Build();

        var logger = host.Services.GetRequiredService<ILogger<BookLookupForm>>();

        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (_, args) =>
        {
            logger.LogError(args.Exception, "Unhandled UI exception");
            Dialogs.ShowError(null, "An unexpected error occurred. The details were written to the application log.");
        };

        Application.Run(host.Services.GetRequiredService<BookLookupForm>());
    }
}
