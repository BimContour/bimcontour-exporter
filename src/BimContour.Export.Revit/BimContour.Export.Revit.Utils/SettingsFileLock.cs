using System;
using System.IO;

namespace BimContour.Export.Revit.Utils;

public class SettingsFileLock : IDisposable
{
	private FileStream _lockStream;

	private readonly string _filePath;

	public SettingsFileLock(string filePath)
	{
		_filePath = filePath;
		_lockStream = new FileStream(_filePath, FileMode.OpenOrCreate, FileAccess.Read, FileShare.None);
	}

	public void Dispose()
	{
		_lockStream?.Dispose();
		_lockStream = null;
	}
}
