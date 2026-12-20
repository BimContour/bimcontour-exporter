using System;
using System.Collections.Generic;
using Microsoft.Extensions.FileSystemGlobbing.Abstractions;
using Microsoft.Extensions.FileSystemGlobbing.Internal;
using Microsoft.Extensions.FileSystemGlobbing.Internal.Patterns;

namespace Microsoft.Extensions.FileSystemGlobbing;

internal class Matcher
{
	private readonly List<IPattern> _includePatterns;

	private readonly List<IPattern> _excludePatterns;

	private readonly List<IncludeOrExcludeValue<IPattern>> _includeOrExcludePatterns;

	private readonly PatternBuilder _builder;

	private readonly StringComparison _comparison;

	private readonly bool _preserveFilterOrder;

	public Matcher()
		: this(StringComparison.OrdinalIgnoreCase, false)
	{
	}

	public Matcher(StringComparison comparisonType)
		: this(comparisonType, false)
	{
	}

	public Matcher(StringComparison comparisonType = StringComparison.OrdinalIgnoreCase, bool preserveFilterOrder = false)
	{
		_comparison = comparisonType;
		_builder = new PatternBuilder(comparisonType);
		_preserveFilterOrder = preserveFilterOrder;
		if (preserveFilterOrder)
		{
			_includeOrExcludePatterns = new List<IncludeOrExcludeValue<IPattern>>();
			return;
		}
		_includePatterns = new List<IPattern>();
		_excludePatterns = new List<IPattern>();
	}

	public virtual Matcher AddInclude(string pattern)
	{
		if (_preserveFilterOrder)
		{
			_includeOrExcludePatterns.Add(new IncludeOrExcludeValue<IPattern>
			{
				Value = _builder.Build(pattern),
				IsInclude = true
			});
		}
		else
		{
			_includePatterns.Add(_builder.Build(pattern));
		}
		return this;
	}

	public virtual Matcher AddExclude(string pattern)
	{
		if (_preserveFilterOrder)
		{
			_includeOrExcludePatterns.Add(new IncludeOrExcludeValue<IPattern>
			{
				Value = _builder.Build(pattern),
				IsInclude = false
			});
		}
		else
		{
			_excludePatterns.Add(_builder.Build(pattern));
		}
		return this;
	}

	public virtual PatternMatchingResult Execute(DirectoryInfoBase directoryInfo)
	{
		_003C9b4d879f_002Db961_002D4513_002Db276_002D2ce224b47007_003EExceptionPolyfills.ThrowIfNull(directoryInfo, "directoryInfo");
		if (!_preserveFilterOrder)
		{
			return new MatcherContext(_includePatterns, _excludePatterns, directoryInfo, _comparison).Execute();
		}
		return new MatcherContext(_includeOrExcludePatterns, directoryInfo, _comparison).Execute();
	}
}
