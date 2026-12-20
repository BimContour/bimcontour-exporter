using System.Collections.Generic;
using System.Threading.Tasks;

namespace Volo.Abp.Localization;

internal interface ILanguageProvider
{
	Task<IReadOnlyList<LanguageInfo>> GetLanguagesAsync();
}
