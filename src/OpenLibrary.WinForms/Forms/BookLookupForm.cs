using System.Text;
using Microsoft.Extensions.Logging;
using OpenLibrary.Core.Books;
using OpenLibrary.Core.Export;
using OpenLibrary.Core.Isbn;
using OpenLibrary.Core.Lookup;
using OpenLibrary.WinForms.Common;

namespace OpenLibrary.WinForms.Forms;

public partial class BookLookupForm : Form
{
    private const int MaxInvalidIsbnsShown = 10;

    private readonly BookLookupService _lookupService;
    private readonly ILogger<BookLookupForm> _logger;

    private BookLookupReport? _lastReport;

    public BookLookupForm(BookLookupService lookupService, ILogger<BookLookupForm> logger)
    {
        _lookupService = lookupService;
        _logger = logger;

        InitializeComponent();
    }

    private async void btnBrowse_Click(object? sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog
        {
            Title = "Select a file with ISBNs",
            Filter = "Text files (*.txt;*.csv)|*.txt;*.csv|All files (*.*)|*.*",
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        await LoadBooksAsync(dialog.FileName);
    }

    private async void btnExport_Click(object? sender, EventArgs e)
    {
        if (_lastReport is null || _lastReport.Books.Count == 0)
        {
            Dialogs.ShowWarning(this, "There are no books to export.");
            return;
        }

        using var dialog = new SaveFileDialog
        {
            Title = "Export books",
            Filter = "CSV files (*.csv)|*.csv",
            DefaultExt = "csv",
            FileName = "books.csv",
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            await using var writer = new StreamWriter(dialog.FileName, append: false, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
            await BookCsvWriter.WriteAsync(writer, _lastReport.Books);

            Dialogs.ShowInfo(this, $"{_lastReport.Books.Count} books were exported to {Path.GetFileName(dialog.FileName)}.");
        }
        catch (IOException exception)
        {
            _logger.LogWarning(exception, "Could not write CSV file {Path}", dialog.FileName);
            Dialogs.ShowError(this, $"The file could not be saved: {exception.Message}");
        }
    }

    private async Task LoadBooksAsync(string path)
    {
        SetBusy(true);

        try
        {
            var text = await File.ReadAllTextAsync(path);
            var parsed = IsbnListParser.Parse(text);

            txtFilePath.Text = path;
            WarnAboutInvalidIsbns(parsed.Invalid);

            if (parsed.Valid.Count == 0)
            {
                ShowReport(new BookLookupReport([], []));
                Dialogs.ShowWarning(this, "The selected file does not contain any valid ISBN.");
                return;
            }

            var report = await _lookupService.LookupAsync(parsed.Valid);
            ShowReport(report);
        }
        catch (HttpRequestException exception)
        {
            _logger.LogWarning(exception, "Open Library request failed");
            Dialogs.ShowError(this, "Open Library could not be reached. Check your internet connection and try again.");
        }
        catch (IOException exception)
        {
            _logger.LogWarning(exception, "Could not read ISBN file {Path}", path);
            Dialogs.ShowError(this, $"The file could not be read: {exception.Message}");
        }
        finally
        {
            SetBusy(false);
        }
    }

    private void ShowReport(BookLookupReport report)
    {
        _lastReport = report;
        dgvBooks.DataSource = report.Books.Select(BookRow.From).ToList();
        btnExport.Enabled = report.Books.Count > 0;

        var status = $"{report.Books.Count} book(s) found, {report.FromCacheCount} from cache.";

        if (report.NotFound.Count > 0)
        {
            status += $" Not found: {string.Join(", ", report.NotFound)}.";
        }

        lblStatus.Text = status;
    }

    private void WarnAboutInvalidIsbns(IReadOnlyList<string> invalid)
    {
        if (invalid.Count == 0)
        {
            return;
        }

        var shown = string.Join(Environment.NewLine, invalid.Take(MaxInvalidIsbnsShown));
        var more = invalid.Count > MaxInvalidIsbnsShown ? $"{Environment.NewLine}...and {invalid.Count - MaxInvalidIsbnsShown} more." : string.Empty;

        Dialogs.ShowWarning(this, $"The following values are not valid ISBNs and were skipped:{Environment.NewLine}{shown}{more}");
    }

    private void SetBusy(bool busy)
    {
        UseWaitCursor = busy;
        btnBrowse.Enabled = !busy;
        btnExport.Enabled = !busy && _lastReport?.Books.Count > 0;

        if (busy)
        {
            lblStatus.Text = "Looking up books on Open Library...";
        }
    }
}
