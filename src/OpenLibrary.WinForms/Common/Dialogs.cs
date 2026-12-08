namespace OpenLibrary.WinForms.Common;

internal static class Dialogs
{
    private const string Caption = "Open Library ISBN Lookup";

    public static void ShowInfo(IWin32Window? owner, string message) =>
        MessageBox.Show(owner, message, Caption, MessageBoxButtons.OK, MessageBoxIcon.Information);

    public static void ShowWarning(IWin32Window? owner, string message) =>
        MessageBox.Show(owner, message, Caption, MessageBoxButtons.OK, MessageBoxIcon.Warning);

    public static void ShowError(IWin32Window? owner, string message) =>
        MessageBox.Show(owner, message, Caption, MessageBoxButtons.OK, MessageBoxIcon.Error);
}
