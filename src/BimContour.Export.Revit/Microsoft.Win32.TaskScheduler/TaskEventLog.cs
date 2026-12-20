using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.Eventing.Reader;
using System.IO;
using System.Security;
using System.Text;
using System.Xml;
using JetBrains.Annotations;

namespace Microsoft.Win32.TaskScheduler;

internal sealed class TaskEventLog : IEnumerable<TaskEvent>, IEnumerable
{
	private const string TSEventLogPath = "Microsoft-Windows-TaskScheduler/Operational";

	private static readonly bool IsVistaOrLater = Environment.OSVersion.Version.Major >= 6;

	public long Count
	{
		get
		{
			using EventLogReader eventLogReader = new EventLogReader(Query);
			long num = 64L;
			long num2 = 0L;
			long num3 = num;
			while (eventLogReader.ReadEvent() != null)
			{
				eventLogReader.Seek(SeekOrigin.Begin, num2 += num);
			}
			bool flag = false;
			while (num2 > 0 && num3 >= 1)
			{
				num2 = ((!flag) ? (num2 - (num3 /= 2)) : (num2 + (num3 /= 2)));
				eventLogReader.Seek(SeekOrigin.Begin, num2);
				flag = eventLogReader.ReadEvent() != null;
			}
			return flag ? (num2 + 1) : num2;
		}
	}

	public bool Enabled
	{
		get
		{
			if (!IsVistaOrLater)
			{
				return false;
			}
			using EventLogConfiguration eventLogConfiguration = new EventLogConfiguration("Microsoft-Windows-TaskScheduler/Operational", Query.Session);
			return eventLogConfiguration.IsEnabled;
		}
		set
		{
			if (!IsVistaOrLater)
			{
				throw new NotSupportedException("Task history not available on systems prior to Windows Vista and Windows Server 2008.");
			}
			using EventLogConfiguration eventLogConfiguration = new EventLogConfiguration("Microsoft-Windows-TaskScheduler/Operational", Query.Session);
			if (eventLogConfiguration.IsEnabled != value)
			{
				eventLogConfiguration.IsEnabled = value;
				eventLogConfiguration.SaveChanges();
			}
		}
	}

	[DefaultValue(false)]
	public bool EnumerateInReverse { get; set; }

	internal EventLogQuery Query { get; private set; }

	public TaskEventLog([CanBeNull] string taskPath)
		: this(".", taskPath)
	{
		Initialize(".", BuildQuery(taskPath), revDir: true);
	}

	public TaskEventLog([NotNull] string machineName, [CanBeNull] string taskPath, string domain = null, string user = null, string password = null)
	{
		Initialize(machineName, BuildQuery(taskPath), revDir: true, domain, user, password);
	}

	public TaskEventLog(DateTime startTime, string taskName = null, string machineName = null, string domain = null, string user = null, string password = null)
	{
		int[] eventIDs = new int[16]
		{
			100, 102, 103, 107, 108, 109, 111, 117, 118, 119,
			120, 121, 122, 123, 124, 125
		};
		Initialize(machineName, BuildQuery(taskName, eventIDs, startTime), revDir: false, domain, user, password);
	}

	public TaskEventLog(string taskName = null, int[] eventIDs = null, DateTime? startTime = null, string machineName = null, string domain = null, string user = null, string password = null)
	{
		Initialize(machineName, BuildQuery(taskName, eventIDs, startTime), revDir: true, domain, user, password);
	}

	public TaskEventLog(string taskName = null, int[] eventIDs = null, int[] levels = null, DateTime? startTime = null, string machineName = null, string domain = null, string user = null, string password = null)
	{
		Initialize(machineName, BuildQuery(taskName, eventIDs, startTime, levels), revDir: true, domain, user, password);
	}

	internal static string BuildQuery(string taskName = null, int[] eventIDs = null, DateTime? startTime = null, int[] levels = null)
	{
		StringBuilder stringBuilder = new StringBuilder("*");
		if (eventIDs != null && eventIDs.Length != 0)
		{
			if (stringBuilder.Length > 1)
			{
				stringBuilder.Append(" and ");
			}
			stringBuilder.AppendFormat("({0})", string.Join(" or ", Array.ConvertAll(eventIDs, (int i) => $"EventID={i}")));
		}
		if (levels != null && levels.Length != 0)
		{
			if (stringBuilder.Length > 1)
			{
				stringBuilder.Append(" and ");
			}
			stringBuilder.AppendFormat("({0})", string.Join(" or ", Array.ConvertAll(levels, (int i) => $"Level={i}")));
		}
		if (startTime.HasValue)
		{
			if (stringBuilder.Length > 1)
			{
				stringBuilder.Append(" and ");
			}
			stringBuilder.AppendFormat("TimeCreated[@SystemTime>='{0}']", XmlConvert.ToString(startTime.Value, XmlDateTimeSerializationMode.RoundtripKind));
		}
		if (stringBuilder.Length > 1)
		{
			stringBuilder.Insert(1, "[System[Provider[@Name='Microsoft-Windows-TaskScheduler'] and ");
			stringBuilder.Append(']');
		}
		if (!string.IsNullOrEmpty(taskName))
		{
			if (stringBuilder.Length == 1)
			{
				stringBuilder.Append('[');
			}
			else
			{
				stringBuilder.Append("] and *[");
			}
			stringBuilder.AppendFormat("EventData[Data[@Name='TaskName']='{0}']", taskName);
		}
		if (stringBuilder.Length > 1)
		{
			stringBuilder.Append(']');
		}
		return $"<QueryList>  <Query Id=\"0\" Path=\"Microsoft-Windows-TaskScheduler/Operational\">    <Select Path=\"Microsoft-Windows-TaskScheduler/Operational\">{stringBuilder}</Select>  </Query></QueryList>";
	}

	private void Initialize(string machineName, string query, bool revDir, string domain = null, string user = null, string password = null)
	{
		if (!IsVistaOrLater)
		{
			throw new NotSupportedException("Enumeration of task history not available on systems prior to Windows Vista and Windows Server 2008.");
		}
		SecureString secureString = null;
		if (password != null)
		{
			secureString = new SecureString();
			foreach (char c in password)
			{
				secureString.AppendChar(c);
			}
		}
		Query = new EventLogQuery("Microsoft-Windows-TaskScheduler/Operational", PathType.LogName, query)
		{
			ReverseDirection = revDir
		};
		if (machineName != null && machineName != "." && !machineName.Equals(Environment.MachineName, StringComparison.InvariantCultureIgnoreCase))
		{
			Query.Session = new EventLogSession(machineName, domain, user, secureString, SessionAuthentication.Default);
		}
	}

	IEnumerator<TaskEvent> IEnumerable<TaskEvent>.GetEnumerator()
	{
		return GetEnumerator(EnumerateInReverse);
	}

	[NotNull]
	public TaskEventEnumerator GetEnumerator(bool reverse)
	{
		Query.ReverseDirection = !reverse;
		return new TaskEventEnumerator(new EventLogReader(Query));
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator(reverse: false);
	}
}
