using System;
using System.Diagnostics;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace CopyBox.Core;

public class ClipboardWatcher : NativeWindow
{
    [DllImport("user32.dll")]
    private static extern bool AddClipboardFormatListener(IntPtr hwnd);
    private readonly HistoryManager _history;
    public ClipboardWatcher(HistoryManager history)
    {
        CreateHandle(new CreateParams());
        AddClipboardFormatListener(Handle);
        _history = history;
    }
    protected override void WndProc(ref Message m)
    {
        if (m.Msg == Global.WmClipboardUpdate)
        {
            OnClipboardChanged();
        }

        base.WndProc(ref m);
    }
    private static string Sha256Hex(byte[] data)
    {
        byte[] hashBytes = SHA256.HashData(data);
        return Convert.ToHexString(hashBytes);
    }
    private void OnClipboardChanged()
    {
        try
        {
            if (Clipboard.ContainsText())
            {
                string text = Clipboard.GetText();
                if (string.IsNullOrEmpty(text)) return;

                string hash = Sha256Hex(Encoding.UTF8.GetBytes(text));

                var item = new ClipboardItem
                {
                    Type = ClipboardItemType.Text,
                    Hash = hash,
                    Text = text
                };

                _history.TryAdd(item);
            }
            else if (Clipboard.ContainsImage())
            {
                using var img = Clipboard.GetImage();
                if (img == null) return;

                using var ms = new MemoryStream();
                img.Save(ms, ImageFormat.Png);
                byte[] pngBytes = ms.ToArray();

                string hash = Sha256Hex(pngBytes);

                if (_history.ContainsHash(hash))
                {
                    Debug.WriteLine($"[图片去重] {hash}");
                    return;
                }

                Directory.CreateDirectory(Global.ImagesFolder);
                string path = Path.Combine(Global.ImagesFolder, hash + ".png");
                File.WriteAllBytes(path, pngBytes);

                var item = new ClipboardItem
                {
                    Type = ClipboardItemType.Image,
                    Hash = hash,
                    Path = path
                };

                _history.TryAdd(item);
            }
            else if (Clipboard.ContainsFileDropList())
            {
                var files = Clipboard.GetFileDropList();
                if (files.Count == 0) return;

                string joined = string.Join("\n", files.Cast<string>());
                string hash = Sha256Hex(Encoding.UTF8.GetBytes(joined));

                var item = new ClipboardItem
                {
                    Type = ClipboardItemType.Files,
                    Hash = hash,
                    Path = files[0] ?? ""
                };

                _history.TryAdd(item);
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[剪贴板读取失败] {ex.Message}");
        }
    }
}