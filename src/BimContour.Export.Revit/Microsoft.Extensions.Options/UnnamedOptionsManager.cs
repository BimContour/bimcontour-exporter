using System.Diagnostics.CodeAnalysis;
using System.Threading;

namespace Microsoft.Extensions.Options;

internal sealed class UnnamedOptionsManager<[_003C619db07c_002D491e_002D4b47_002Dbcc1_002Dbac94388a6f7_003EDynamicallyAccessedMembers(_003C619db07c_002D491e_002D4b47_002Dbcc1_002Dbac94388a6f7_003EDynamicallyAccessedMemberTypes.PublicParameterlessConstructor)] TOptions> : IOptions<TOptions> where TOptions : class
{
	private readonly IOptionsFactory<TOptions> _factory;

	private object _syncObj;

	private volatile TOptions _value;

	public TOptions Value
	{
		get
		{
			TOptions value = _value;
			if (value != null)
			{
				return value;
			}
			lock (_syncObj ?? Interlocked.CompareExchange(ref _syncObj, new object(), null) ?? _syncObj)
			{
				return _value ?? (_value = _factory.Create(Options.DefaultName));
			}
		}
	}

	public UnnamedOptionsManager(IOptionsFactory<TOptions> factory)
	{
		_factory = factory;
	}
}
