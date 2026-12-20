namespace Microsoft.Win32.TaskScheduler;

internal sealed class TaskFolderSnapshot : SnapshotItem
{
	internal TaskFolderSnapshot(string path, string sddl)
		: base(path, sddl)
	{
	}
}
