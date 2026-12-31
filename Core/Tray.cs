using System.Drawing;
using System.Windows.Forms;

namespace CopyBox.Core;

public class Tray
{
    private NotifyIcon? _tray;

    public void Show()
    {
        var tray = new NotifyIcon();
        tray.Icon = SystemIcons.Application;
        tray.Text = "CopyBox";
        tray.Visible = true;

        var menu = new ContextMenuStrip();
        menu.Items.Add("退出", null, (_, _) =>
        {
            tray.Visible = false;
            tray.Dispose();
            Application.Exit();
        });

        tray.ContextMenuStrip = menu;
        _tray = tray;
    }
}