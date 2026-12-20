using System;
using System.Runtime.InteropServices;

namespace Microsoft.Net.Http.Server;

internal sealed class TimeoutManager
{
	private static readonly int TimeoutLimitSize = Marshal.SizeOf<HttpApi.HTTP_TIMEOUT_LIMIT_INFO>();

	private UrlGroup _urlGroup;

	private int[] _timeouts;

	private uint _minSendBytesPerSecond;

	public TimeSpan EntityBody
	{
		get
		{
			return GetTimeSpanTimeout(HttpApi.HTTP_TIMEOUT_TYPE.EntityBody);
		}
		set
		{
			SetTimeSpanTimeout(HttpApi.HTTP_TIMEOUT_TYPE.EntityBody, value);
		}
	}

	public TimeSpan DrainEntityBody
	{
		get
		{
			return GetTimeSpanTimeout(HttpApi.HTTP_TIMEOUT_TYPE.DrainEntityBody);
		}
		set
		{
			SetTimeSpanTimeout(HttpApi.HTTP_TIMEOUT_TYPE.DrainEntityBody, value);
		}
	}

	public TimeSpan RequestQueue
	{
		get
		{
			return GetTimeSpanTimeout(HttpApi.HTTP_TIMEOUT_TYPE.RequestQueue);
		}
		set
		{
			SetTimeSpanTimeout(HttpApi.HTTP_TIMEOUT_TYPE.RequestQueue, value);
		}
	}

	public TimeSpan IdleConnection
	{
		get
		{
			return GetTimeSpanTimeout(HttpApi.HTTP_TIMEOUT_TYPE.IdleConnection);
		}
		set
		{
			SetTimeSpanTimeout(HttpApi.HTTP_TIMEOUT_TYPE.IdleConnection, value);
		}
	}

	public TimeSpan HeaderWait
	{
		get
		{
			return GetTimeSpanTimeout(HttpApi.HTTP_TIMEOUT_TYPE.HeaderWait);
		}
		set
		{
			SetTimeSpanTimeout(HttpApi.HTTP_TIMEOUT_TYPE.HeaderWait, value);
		}
	}

	public long MinSendBytesPerSecond
	{
		get
		{
			return _minSendBytesPerSecond;
		}
		set
		{
			if (value < 0 || value > uint.MaxValue)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			SetUrlGroupTimeouts(_timeouts, (uint)value);
			_minSendBytesPerSecond = (uint)value;
		}
	}

	internal TimeoutManager()
	{
		_timeouts = new int[5];
	}

	private TimeSpan GetTimeSpanTimeout(HttpApi.HTTP_TIMEOUT_TYPE type)
	{
		return new TimeSpan(0, 0, _timeouts[(int)type]);
	}

	private void SetTimeSpanTimeout(HttpApi.HTTP_TIMEOUT_TYPE type, TimeSpan value)
	{
		long num = Convert.ToInt64(value.TotalSeconds);
		if (num < 0 || num > 65535)
		{
			throw new ArgumentOutOfRangeException("value");
		}
		int[] array = (int[])_timeouts.Clone();
		array[(int)type] = (int)num;
		SetUrlGroupTimeouts(array, _minSendBytesPerSecond);
		_timeouts[(int)type] = (int)num;
	}

	internal void SetUrlGroupTimeouts(UrlGroup urlGroup)
	{
		_urlGroup = urlGroup;
		SetUrlGroupTimeouts(_timeouts, _minSendBytesPerSecond);
	}

	private unsafe void SetUrlGroupTimeouts(int[] timeouts, uint minSendBytesPerSecond)
	{
		if (_urlGroup != null)
		{
			HttpApi.HTTP_TIMEOUT_LIMIT_INFO hTTP_TIMEOUT_LIMIT_INFO = new HttpApi.HTTP_TIMEOUT_LIMIT_INFO
			{
				Flags = HttpApi.HTTP_FLAGS.HTTP_RECEIVE_REQUEST_FLAG_COPY_BODY,
				DrainEntityBody = (ushort)timeouts[1],
				EntityBody = (ushort)timeouts[0],
				RequestQueue = (ushort)timeouts[2],
				IdleConnection = (ushort)timeouts[3],
				HeaderWait = (ushort)timeouts[4],
				MinSendRate = minSendBytesPerSecond
			};
			IntPtr info = new IntPtr(&hTTP_TIMEOUT_LIMIT_INFO);
			_urlGroup.SetProperty(HttpApi.HTTP_SERVER_PROPERTY.HttpServerTimeoutsProperty, info, (uint)TimeoutLimitSize);
		}
	}
}
