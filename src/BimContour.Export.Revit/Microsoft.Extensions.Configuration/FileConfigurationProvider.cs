using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.ExceptionServices;
using System.Text;
using System.Threading;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Primitives;

namespace Microsoft.Extensions.Configuration;

internal abstract class FileConfigurationProvider : ConfigurationProvider, IDisposable
{
	private readonly IDisposable _changeTokenRegistration;

	public FileConfigurationSource Source { get; }

	public FileConfigurationProvider(FileConfigurationSource source)
	{
		_003Cb31907d0_002D9be7_002D4d10_002Db6a3_002D6eeb22f33a85_003EExceptionPolyfills.ThrowIfNull(source, "source");
		Source = source;
		if (Source.ReloadOnChange && Source.FileProvider != null)
		{
			_changeTokenRegistration = ChangeToken.OnChange(() => Source.FileProvider.Watch(Source.Path), () =>
			{
				Thread.Sleep(Source.ReloadDelay);
				Load(reload: true);
			});
		}
	}

	public override string ToString()
	{
		return GetType().Name + " for '" + Source.Path + "' (" + (Source.Optional ? "Optional" : "Required") + ")";
	}

	private void Load(bool reload)
	{
		IFileInfo fileInfo = Source.FileProvider?.GetFileInfo(Source.Path ?? string.Empty);
		if (fileInfo == null || !fileInfo.Exists)
		{
			if (Source.Optional | reload)
			{
				Data = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
			}
			else
			{
				StringBuilder stringBuilder = new StringBuilder(_003Cb31907d0_002D9be7_002D4d10_002Db6a3_002D6eeb22f33a85_003ESR.Format(_003Cb31907d0_002D9be7_002D4d10_002Db6a3_002D6eeb22f33a85_003ESR.Error_FileNotFound, Source.Path));
				if (!string.IsNullOrEmpty(fileInfo?.PhysicalPath))
				{
					stringBuilder.Append(_003Cb31907d0_002D9be7_002D4d10_002Db6a3_002D6eeb22f33a85_003ESR.Format(_003Cb31907d0_002D9be7_002D4d10_002Db6a3_002D6eeb22f33a85_003ESR.Error_ExpectedPhysicalPath, fileInfo.PhysicalPath));
				}
				HandleException(ExceptionDispatchInfo.Capture(new FileNotFoundException(stringBuilder.ToString())));
			}
		}
		else
		{
			using Stream stream = OpenRead(fileInfo);
			try
			{
				Load(stream);
			}
			catch (Exception innerException)
			{
				if (reload)
				{
					Data = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
				}
				InvalidDataException source = new InvalidDataException(_003Cb31907d0_002D9be7_002D4d10_002Db6a3_002D6eeb22f33a85_003ESR.Format(_003Cb31907d0_002D9be7_002D4d10_002Db6a3_002D6eeb22f33a85_003ESR.Error_FailedToLoad, fileInfo.PhysicalPath), innerException);
				HandleException(ExceptionDispatchInfo.Capture(source));
			}
		}
		OnReload();
		static Stream OpenRead(IFileInfo fileInfo2)
		{
			if (fileInfo2.PhysicalPath != null)
			{
				return new FileStream(fileInfo2.PhysicalPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite, 1, FileOptions.SequentialScan);
			}
			return fileInfo2.CreateReadStream();
		}
	}

	public override void Load()
	{
		Load(reload: false);
	}

	public abstract void Load(Stream stream);

	private void HandleException(ExceptionDispatchInfo info)
	{
		bool flag = false;
		if (Source.OnLoadException != null)
		{
			FileLoadExceptionContext fileLoadExceptionContext = new FileLoadExceptionContext
			{
				Provider = this,
				Exception = info.SourceException
			};
			Source.OnLoadException(fileLoadExceptionContext);
			flag = fileLoadExceptionContext.Ignore;
		}
		if (!flag)
		{
			info.Throw();
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
	}

	protected virtual void Dispose(bool disposing)
	{
		_changeTokenRegistration?.Dispose();
	}
}
