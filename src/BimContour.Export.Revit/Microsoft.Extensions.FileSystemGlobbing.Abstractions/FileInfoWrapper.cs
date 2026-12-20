using System;
using System.IO;

namespace Microsoft.Extensions.FileSystemGlobbing.Abstractions;

internal class FileInfoWrapper : FileInfoBase
{
	private readonly FileInfo _fileInfo;

	public override string Name => _fileInfo.Name;

	public override string FullName => _fileInfo.FullName;

	public override DirectoryInfoBase? ParentDirectory => new DirectoryInfoWrapper(_fileInfo.Directory);

	public FileInfoWrapper(FileInfo fileInfo)
	{
		_003C9b4d879f_002Db961_002D4513_002Db276_002D2ce224b47007_003EExceptionPolyfills.ThrowIfNull(fileInfo, "fileInfo");
		_fileInfo = fileInfo;
	}
}
