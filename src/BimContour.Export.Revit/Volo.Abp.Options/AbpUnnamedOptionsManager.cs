using Microsoft.Extensions.Options;

namespace Volo.Abp.Options;

internal class AbpUnnamedOptionsManager<TOptions> : IOptions<TOptions> where TOptions : class
{
	private readonly IOptionsFactory<TOptions> _factory;

	private TOptions? _value;

	public TOptions Value
	{
		get
		{
			TOptions value = _value;
			if (value != null)
			{
				return value;
			}
			_value = _factory.Create(Microsoft.Extensions.Options.Options.DefaultName);
			return _value;
		}
	}

	public AbpUnnamedOptionsManager(IOptionsFactory<TOptions> factory)
	{
		_factory = factory;
	}
}
