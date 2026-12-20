using System;
using System.Diagnostics;

namespace BimContour.Export.Domain.Services;

internal class Timing
{
	private TimeSpan duration;

	private TimeSpan[] threads;

	public Timing()
	{
		duration = new TimeSpan(0L);
		threads = new TimeSpan[Process.GetCurrentProcess().Threads.Count];
	}

	public void StartTime()
	{
		GC.Collect();
		GC.WaitForPendingFinalizers();
		for (int i = 0; i < threads.Length; i++)
		{
			threads[i] = Process.GetCurrentProcess().Threads[i].UserProcessorTime;
		}
	}

	public void StopTime()
	{
		for (int i = 0; i < threads.Length; i++)
		{
			TimeSpan timeSpan = Process.GetCurrentProcess().Threads[i].UserProcessorTime.Subtract(threads[i]);
			if (timeSpan > TimeSpan.Zero)
			{
				duration = timeSpan;
			}
		}
	}

	public TimeSpan Result()
	{
		return duration;
	}
}
