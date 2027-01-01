using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;

namespace CopyBox.Core;

public enum ClipboardItemType
{
    Text,
    Image,
    Files
}
public class ClipboardItem
{
    public ClipboardItemType Type { get; set; }
    public string Hash { get; set; } = "";
    public string Text { get; set; } = "";
    public string Path { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
public class HistoryManager
{
    private readonly List<ClipboardItem> _history = new();
    public int Count => _history.Count;
    public IReadOnlyList<ClipboardItem> Items => _history;
    public bool ContainsHash(string hash)
    {
        foreach (var item in _history)
        {
            if (item.Hash == hash)
            {
                return true;
            }
        }
        return false;
    }
    public bool TryAdd(ClipboardItem item)
    {
        if (ContainsHash(item.Hash))
        {
            Debug.WriteLine($"existing: {item.Hash}");
            return false;
        }

        _history.Insert(0, item);

        if (_history.Count > Global.MaxHistoryItems)
        {
            _history.RemoveAt(_history.Count - 1);
        }

        Debug.WriteLine($"addition={item.Type}, count={_history.Count}");
        return true;
    }
}
