using System;
using System.Windows.Forms;
using CopyBox.Core;

namespace CopyBox;

internal static class Program
{
    private static Tray? _trayManager;

    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        _trayManager = new Tray();
        _trayManager.Show();

        Application.Run();
    }
}