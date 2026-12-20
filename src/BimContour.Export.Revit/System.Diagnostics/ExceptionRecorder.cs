namespace System.Diagnostics;

internal delegate void ExceptionRecorder(Activity activity, Exception exception, ref TagList tags);
