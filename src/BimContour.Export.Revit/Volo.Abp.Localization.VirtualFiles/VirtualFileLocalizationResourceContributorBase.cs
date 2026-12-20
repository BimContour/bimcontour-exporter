using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Primitives;
using Volo.Abp.Internal;
using Volo.Abp.VirtualFileSystem;

namespace Volo.Abp.Localization.VirtualFiles;

internal abstract class VirtualFileLocalizationResourceContributorBase : ILocalizationResourceContributor
{
	private readonly string _virtualPath;

	private IVirtualFileProvider _virtualFileProvider;

	private Dictionary<string, ILocalizationDictionary>? _dictionaries;

	private bool _subscribedForChanges;

	private readonly object _syncObj = new object();

	public bool IsDynamic => false;

	protected VirtualFileLocalizationResourceContributorBase(string virtualPath)
	{
		_virtualPath = virtualPath;
	}

	public virtual void Initialize(LocalizationResourceInitializationContext context)
	{
		_virtualFileProvider = context.ServiceProvider.GetRequiredService<IVirtualFileProvider>();
	}

	public virtual LocalizedString? GetOrNull(string cultureName, string name)
	{
		return GetDictionaries().GetOrDefault(cultureName)?.GetOrNull(name);
	}

	public virtual void Fill(string cultureName, Dictionary<string, LocalizedString> dictionary)
	{
		GetDictionaries().GetOrDefault(cultureName)?.Fill(dictionary);
	}

	public Task FillAsync(string cultureName, Dictionary<string, LocalizedString> dictionary)
	{
		Fill(cultureName, dictionary);
		return Task.CompletedTask;
	}

	public Task<IEnumerable<string>> GetSupportedCulturesAsync()
	{
		return Task.FromResult((IEnumerable<string>)GetDictionaries().Keys);
	}

	private Dictionary<string, ILocalizationDictionary> GetDictionaries()
	{
		Dictionary<string, ILocalizationDictionary> dictionaries = _dictionaries;
		if (dictionaries != null)
		{
			return dictionaries;
		}
		lock (_syncObj)
		{
			dictionaries = _dictionaries;
			if (dictionaries != null)
			{
				return dictionaries;
			}
			if (!_subscribedForChanges)
			{
				ChangeToken.OnChange(() => _virtualFileProvider.Watch(_virtualPath.EnsureEndsWith('/') + "*.*"), () =>
				{
					_dictionaries = null;
				});
				_subscribedForChanges = true;
			}
			return _dictionaries = CreateDictionaries();
		}
	}

	private Dictionary<string, ILocalizationDictionary> CreateDictionaries()
	{
		Dictionary<string, Dictionary<string, LocalizedString>> dictionary = new Dictionary<string, Dictionary<string, LocalizedString>>();
		foreach (IFileInfo item in (from f in _virtualFileProvider.GetDirectoryContents(_virtualPath)
			where !f.IsDirectory && CanParseFile(f)
			select f).OrderBy((IFileInfo f) => f.Name, StringComparer.Ordinal))
		{
			ILocalizationDictionary localizationDictionary = CreateDictionaryFromFile(item);
			if (localizationDictionary != null)
			{
				if (!dictionary.TryGetValue(localizationDictionary.CultureName, out var value))
				{
					value = new Dictionary<string, LocalizedString>();
					dictionary[localizationDictionary.CultureName] = value;
				}
				localizationDictionary.Fill(value);
			}
		}
		return ((IEnumerable<KeyValuePair<string, Dictionary<string, LocalizedString>>>)dictionary).ToDictionary((Func<KeyValuePair<string, Dictionary<string, LocalizedString>>, string>)((KeyValuePair<string, Dictionary<string, LocalizedString>> kvp) => kvp.Key), (Func<KeyValuePair<string, Dictionary<string, LocalizedString>>, ILocalizationDictionary>)((KeyValuePair<string, Dictionary<string, LocalizedString>> kvp) => new StaticLocalizationDictionary(kvp.Key, kvp.Value)));
	}

	protected abstract bool CanParseFile(IFileInfo file);

	protected virtual ILocalizationDictionary? CreateDictionaryFromFile(IFileInfo file)
	{
		using Stream stream = file.CreateReadStream();
		try
		{
			return CreateDictionaryFromFileContent(Utf8Helper.ReadStringFromStream(stream));
		}
		catch (Exception innerException)
		{
			throw new AbpException("Invalid localization file format: " + (file.GetVirtualOrPhysicalPathOrNull() ?? file.Name), innerException);
		}
	}

	protected abstract ILocalizationDictionary? CreateDictionaryFromFileContent(string fileContent);
}
