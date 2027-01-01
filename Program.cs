using System;
using System.Windows.Forms;
using CopyBox.Core;

namespace CopyBox;

internal static class Program
{
    private static Tray? _trayManager;
    private static ClipboardWatcher? _clipboardWatcher;
    private static HistoryManager? _historyManager;

    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        _historyManager = new HistoryManager();
        _trayManager = new Tray();
        _trayManager.Show();
        _clipboardWatcher = new ClipboardWatcher(_historyManager);
        Application.Run();
    }
}