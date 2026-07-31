using System.Collections.Concurrent;
using System.Diagnostics;

namespace TagBites.IO.Utils;

internal class ProcessNameCache
{
    private static readonly ProcessNameCache s_instance = new();

    public static ProcessNameCache Instance => s_instance;

    private readonly ConcurrentDictionary<int, string> _processes = new();

    private ProcessNameCache()
    { }


    public string? GetName(int id)
    {
        if (_processes.TryGetValue(id, out var name))
            return name;

        try
        {
            var process = Process.GetProcessById(id);
            var processName = process.ProcessName;

            process.EnableRaisingEvents = true;
            process.Exited += OnProcessExited;

            if (!_processes.TryAdd(id, processName))
                process.Dispose();

            return processName;
        }
        catch
        {
            return null;
        }
    }
    private void OnProcessExited(object? sender, EventArgs eventArgs)
    {
        var process = (Process)sender!;

        _processes.TryRemove(process.Id, out _);
        process.Dispose();
    }
}
