using System.Globalization;
using System.Runtime.Serialization;

namespace System.Linq.Dynamic.Core.Exceptions;

[Serializable]
internal sealed class ParseException : Exception
{
	private const int UnknownPosition = -1;

	public int Position { get; }

	public ParseException(string message, Exception? innerException = null)
		: this(message, -1, innerException)
	{
	}

	public ParseException(string message, int position, Exception? innerException = null)
		: base(message, innerException)
	{
		Position = position;
	}

	public override string ToString()
	{
		string text = string.Format(CultureInfo.CurrentCulture, "{0} (at index {1})", Message, Position);
		if (InnerException != null)
		{
			text = $"{text} ---> {InnerException}{Environment.NewLine}   --- End of inner exception stack trace ---";
		}
		if (StackTrace != null)
		{
			text = text + Environment.NewLine + StackTrace;
		}
		return text;
	}

	private ParseException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
		Position = (int)info.GetValue("position", typeof(int));
	}

	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		base.GetObjectData(info, context);
		info.AddValue("position", Position);
	}
}
