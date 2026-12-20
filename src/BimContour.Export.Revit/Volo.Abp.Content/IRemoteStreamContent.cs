using System;
using System.IO;

namespace Volo.Abp.Content;

internal interface IRemoteStreamContent : IDisposable
{
	string? FileName { get; }

	string ContentType { get; }

	long? ContentLength { get; }

	Stream GetStream();
}
