using System;
using System.Buffers.Binary;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Threading;
using Microsoft.Extensions.FileSystemGlobbing;
using Microsoft.Extensions.FileSystemGlobbing.Abstractions;
using Microsoft.Extensions.Primitives;

namespace Microsoft.Extensions.FileProviders.Physical;

internal class PollingWildCardChangeToken : IPollingChangeToken, IChangeToken
{
	private readonly object _enumerationLock = new object();

	private readonly DirectoryInfoBase _directoryInfo;

	private readonly Matcher _matcher;

	private bool _changed;

	private DateTime _lastScanTimeUtc;

	private byte[] _byteBuffer;

	private byte[] _previousHash;

	private CancellationTokenSource _tokenSource;

	private CancellationChangeToken _changeToken;

	public bool ActiveChangeCallbacks { get; internal set; }

	internal TimeSpan PollingInterval { get; set; } = PhysicalFilesWatcher.DefaultPollingInterval;

	internal CancellationTokenSource? CancellationTokenSource
	{
		get
		{
			return _tokenSource;
		}
		[param: _003Cba356830_002Dfbd7_002D4fe9_002D91dc_002D98e06a0c4fc2_003EDisallowNull]
		set
		{
			_tokenSource = value;
			_changeToken = new CancellationChangeToken(_tokenSource.Token);
		}
	}

	CancellationTokenSource? IPollingChangeToken.CancellationTokenSource => CancellationTokenSource;

	private IClock Clock { get; }

	public bool HasChanged
	{
		get
		{
			if (_changed)
			{
				return true;
			}
			if (ShouldRefresh())
			{
				lock (_enumerationLock)
				{
					if (!_changed && ShouldRefresh())
					{
						_changed = CalculateChanges();
					}
				}
			}
			return _changed;
			bool ShouldRefresh()
			{
				return Clock.UtcNow - _lastScanTimeUtc >= PollingInterval;
			}
		}
	}

	public PollingWildCardChangeToken(string root, string pattern)
		: this(new DirectoryInfoWrapper(new DirectoryInfo(root)), pattern, Microsoft.Extensions.FileProviders.Physical.Clock.Instance)
	{
	}

	internal PollingWildCardChangeToken(DirectoryInfoBase directoryInfo, string pattern, IClock clock)
	{
		_directoryInfo = directoryInfo;
		Clock = clock;
		_matcher = new Matcher(StringComparison.OrdinalIgnoreCase);
		_matcher.AddInclude(pattern);
		CalculateChanges();
	}

	private bool CalculateChanges()
	{
		IOrderedEnumerable<FilePatternMatch> orderedEnumerable = _matcher.Execute(_directoryInfo).Files.OrderBy((FilePatternMatch f) => f.Path, StringComparer.Ordinal);
		using (IncrementalHash incrementalHash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256))
		{
			foreach (FilePatternMatch item in orderedEnumerable)
			{
				DateTime lastWriteUtc = GetLastWriteUtc(item.Path);
				if (_lastScanTimeUtc.Ticks != 0L && _lastScanTimeUtc < lastWriteUtc)
				{
					return true;
				}
				ComputeHash(incrementalHash, item.Path, lastWriteUtc);
			}
			byte[] hashAndReset = incrementalHash.GetHashAndReset();
			if (_previousHash == null)
			{
				_previousHash = hashAndReset;
			}
			else if (!MemoryExtensions.AsSpan(_previousHash).SequenceEqual(MemoryExtensions.AsSpan(hashAndReset)))
			{
				return true;
			}
			_lastScanTimeUtc = Clock.UtcNow;
		}
		return false;
	}

	protected virtual DateTime GetLastWriteUtc(string path)
	{
		string text = Path.Combine(_directoryInfo.FullName, path);
		return FileSystemInfoHelper.GetFileLinkTargetLastWriteTimeUtc(text) ?? File.GetLastWriteTimeUtc(text);
	}

	private void ComputeHash(IncrementalHash sha256, string path, DateTime lastChangedUtc)
	{
		int num = path.Length * 2;
		if (_byteBuffer == null || num > _byteBuffer.Length)
		{
			_byteBuffer = new byte[Math.Max(num, 256)];
		}
		MemoryMarshal.AsBytes<char>(path).CopyTo(MemoryExtensions.AsSpan(_byteBuffer));
		sha256.AppendData(_byteBuffer, 0, num);
		BinaryPrimitives.WriteInt64LittleEndian(_byteBuffer, lastChangedUtc.Ticks);
		sha256.AppendData(_byteBuffer, 0, 8);
	}

	IDisposable IChangeToken.RegisterChangeCallback(Action<object> callback, object state)
	{
		if (!ActiveChangeCallbacks)
		{
			return _003Cba356830_002Dfbd7_002D4fe9_002D91dc_002D98e06a0c4fc2_003EEmptyDisposable.Instance;
		}
		return _changeToken.RegisterChangeCallback(callback, state);
	}
}
