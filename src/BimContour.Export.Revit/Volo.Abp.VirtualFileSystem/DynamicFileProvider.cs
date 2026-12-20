using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Primitives;
using Volo.Abp.DependencyInjection;

namespace Volo.Abp.VirtualFileSystem;

internal class DynamicFileProvider : DictionaryBasedFileProvider, IDynamicFileProvider, IFileProvider, ISingletonDependency
{
	protected struct ChangeTokenInfo(CancellationTokenSource tokenSource, CancellationChangeToken changeToken)
	{
		public CancellationTokenSource TokenSource { get; } = tokenSource;

		public CancellationChangeToken ChangeToken { get; } = changeToken;
	}

	protected override IDictionary<string, IFileInfo> Files => DynamicFiles;

	protected ConcurrentDictionary<string, IFileInfo> DynamicFiles { get; }

	protected ConcurrentDictionary<string, ChangeTokenInfo> FilePathTokenLookup { get; }

	public DynamicFileProvider()
	{
		FilePathTokenLookup = new ConcurrentDictionary<string, ChangeTokenInfo>(StringComparer.OrdinalIgnoreCase);
		DynamicFiles = new ConcurrentDictionary<string, IFileInfo>();
	}

	public virtual void AddOrUpdate(IFileInfo fileInfo)
	{
		string virtualOrPhysicalPathOrNull = fileInfo.GetVirtualOrPhysicalPathOrNull();
		DynamicFiles.AddOrUpdate(virtualOrPhysicalPathOrNull, fileInfo, (string key, IFileInfo value) => fileInfo);
		ReportChange(virtualOrPhysicalPathOrNull);
	}

	public virtual bool Delete(string filePath)
	{
		if (!DynamicFiles.TryRemove(filePath, out IFileInfo _))
		{
			return false;
		}
		ReportChange(filePath);
		return true;
	}

	public override IChangeToken Watch(string filter)
	{
		return GetOrAddChangeToken(filter);
	}

	private IChangeToken GetOrAddChangeToken(string filePath)
	{
		if (!FilePathTokenLookup.TryGetValue(filePath, out var value))
		{
			CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
			CancellationChangeToken changeToken = new CancellationChangeToken(cancellationTokenSource.Token);
			value = new ChangeTokenInfo(cancellationTokenSource, changeToken);
			value = FilePathTokenLookup.GetOrAdd(filePath, value);
		}
		return value.ChangeToken;
	}

	protected virtual void ReportChange(string filePath)
	{
		if (FilePathTokenLookup.TryRemove(filePath, out var value))
		{
			value.TokenSource.Cancel();
		}
	}
}
