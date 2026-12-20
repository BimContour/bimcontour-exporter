using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using Autodesk.Revit.UI;
using BimContour.Revit.BiExport.Contracts;

namespace BimContour.Revit.BiExport.Host;

/// <summary>
///     Loads the newest exporter module build without restarting Revit. Release uses the stable
///     module next to the host. Debug/deploy builds get a unique assembly name
///     (BimContour.Revit.BiExport.&lt;DevStamp&gt;) and are copied by <c>make deploy</c> to
///     <c>%APPDATA%\Autodesk\Revit\Addins\&lt;year&gt;\BimContour.Revit.BiExport.Hot\&lt;stamp&gt;\</c>.
///     Every ribbon click scans that folder and, when a newer stamp exists, loads it from bytes
///     into the running process (old assemblies are never unloaded, as in the BimContour plugin host).
/// </summary>
internal static class HotModuleHost
{
    private static readonly object Sync = new();
    private static readonly Regex ModuleFile = new(
        @"^BimContour\.Revit\.BiExport(?:\.(\d+))?\.dll$",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
    private static LoadedModule? _current;
    private static string _resolverDirectory = string.Empty;
    private static bool _resolverInstalled;

    public static void Run(UIApplication application)
    {
        lock (Sync)
        {
            var candidate = FindNewestCandidate();
            if (candidate is null)
                throw new InvalidOperationException("Не найден модуль BimContour.Revit.BiExport. Установите Release-сборку или выполните make deploy.");

            if (_current is not null && candidate.Stamp <= _current.Stamp)
            {
                _current.Instance.Start(application);
                return;
            }

            HostLog.Write("найден новый модуль: stamp=" + candidate.Stamp + " file=" + candidate.File);
            EnsureResolver(candidate.Directory);
            var assembly = Assembly.Load(File.ReadAllBytes(candidate.File));
            var type = assembly.GetTypes().FirstOrDefault(item =>
                typeof(IBiExportAddin).IsAssignableFrom(item) && item.IsClass && !item.IsAbstract);
            if (type is null)
                throw new InvalidOperationException("В сборке модуля нет реализации IBiExportAddin: " + candidate.File);
            var next = (IBiExportAddin)Activator.CreateInstance(type)!;

            if (_current is not null)
            {
                try
                {
                    _current.Instance.Stop();
                }
                catch (Exception exception)
                {
                    HostLog.Write("ошибка остановки предыдущего модуля: " + exception.Message);
                }
            }

            _current = new LoadedModule(candidate.Stamp, candidate.File, next);
            HostLog.Write("модуль загружен из байтов: " + candidate.File + " (" + next.Version + ")");
            next.Start(application);
        }
    }

    public static void Shutdown()
    {
        lock (Sync)
        {
            if (_current is null) return;
            try
            {
                _current.Instance.Stop();
            }
            catch (Exception exception)
            {
                HostLog.Write("ошибка остановки модуля: " + exception.Message);
            }

            _current = null;
        }
    }

    private static Candidate? FindNewestCandidate()
    {
        var candidates = new List<Candidate>();
        var hostDirectory = Path.GetDirectoryName(typeof(HotModuleHost).Assembly.Location);
        if (string.IsNullOrEmpty(hostDirectory)) return null;

        CollectDirectory(candidates, hostDirectory, null);

        // The host is installed as <Addins>\<year>\BimContour.Revit.BiExport.Host.
        var addinsVersionDirectory = Directory.GetParent(hostDirectory)?.FullName;
        if (!string.IsNullOrEmpty(addinsVersionDirectory))
        {
            var hotRoot = Path.Combine(addinsVersionDirectory, "BimContour.Revit.BiExport.Hot");
            if (Directory.Exists(hotRoot))
            {
                foreach (var directory in Directory.GetDirectories(hotRoot))
                {
                    if (!long.TryParse(Path.GetFileName(directory), out var directoryStamp)) continue;
                    CollectDirectory(candidates, directory, directoryStamp);
                }
            }
        }

        return candidates
            .OrderByDescending(item => item.Stamp)
            .ThenByDescending(item => File.GetLastWriteTimeUtc(item.File))
            .FirstOrDefault();
    }

    private static void CollectDirectory(ICollection<Candidate> candidates, string directory, long? directoryStamp)
    {
        foreach (var file in Directory.GetFiles(directory, "BimContour.Revit.BiExport*.dll"))
        {
            var match = ModuleFile.Match(Path.GetFileName(file));
            if (!match.Success) continue;
            var stamp = match.Groups[1].Success
                ? long.Parse(match.Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture)
                : (directoryStamp ?? 0L);
            candidates.Add(new Candidate(stamp, file, directory));
        }
    }

    private static void EnsureResolver(string directory)
    {
        _resolverDirectory = directory;
        if (_resolverInstalled) return;
        AppDomain.CurrentDomain.AssemblyResolve += ResolveFromModuleDirectory;
        _resolverInstalled = true;
    }

    private static Assembly? ResolveFromModuleDirectory(object? sender, ResolveEventArgs args)
    {
        try
        {
            var name = new AssemblyName(args.Name).Name;
            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(_resolverDirectory)) return null;
            var path = Path.Combine(_resolverDirectory, name + ".dll");
            if (!File.Exists(path)) return null;
            return Assembly.Load(File.ReadAllBytes(path));
        }
        catch (Exception)
        {
            return null;
        }
    }

    private sealed record Candidate(long Stamp, string File, string Directory);

    private sealed record LoadedModule(long Stamp, string File, IBiExportAddin Instance);
}
