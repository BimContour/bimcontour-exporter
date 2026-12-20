namespace System.Text.Json;

internal struct JsonDocumentOptions
{
	internal const int DefaultMaxDepth = 64;

	private int _maxDepth;

	private JsonCommentHandling _commentHandling;

	public JsonCommentHandling CommentHandling
	{
		readonly get
		{
			return _commentHandling;
		}
		set
		{
			if ((int)value > 1)
			{
				throw new ArgumentOutOfRangeException("value", _003C827fbed1_002Def98_002D4bbe_002D9fdd_002Daec5b94fa338_003ESR.JsonDocumentDoesNotSupportComments);
			}
			_commentHandling = value;
		}
	}

	public int MaxDepth
	{
		readonly get
		{
			return _maxDepth;
		}
		set
		{
			if (value < 0)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException_MaxDepthMustBePositive("value");
			}
			_maxDepth = value;
		}
	}

	public bool AllowTrailingCommas { get; set; }

	public bool AllowDuplicateProperties
	{
		get
		{
			return !field;
		}
		set
		{
			field = !value;
		}
	}

	internal JsonReaderOptions GetReaderOptions()
	{
		return new JsonReaderOptions
		{
			AllowTrailingCommas = AllowTrailingCommas,
			CommentHandling = CommentHandling,
			MaxDepth = MaxDepth
		};
	}
}
