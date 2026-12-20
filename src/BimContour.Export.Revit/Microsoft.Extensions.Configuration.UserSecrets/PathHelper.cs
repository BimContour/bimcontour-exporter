using System;
using System.IO;

namespace Microsoft.Extensions.Configuration.UserSecrets;

internal class PathHelper
{
	internal const string SecretsFileName = "secrets.json";

	public static string GetSecretsPathFromSecretsId(string userSecretsId)
	{
		return InternalGetSecretsPathFromSecretsId(userSecretsId, throwIfNoRoot: true);
	}

	internal static string InternalGetSecretsPathFromSecretsId(string userSecretsId, bool throwIfNoRoot)
	{
		if (string.IsNullOrEmpty(userSecretsId))
		{
			throw new ArgumentException(_003C5d5fe6bf_002Dc7c1_002D4a84_002Da071_002Dc3f0d7110960_003ESR.Common_StringNullOrEmpty, "userSecretsId");
		}
		int num = userSecretsId.IndexOfAny(Path.GetInvalidFileNameChars());
		if (num != -1)
		{
			throw new InvalidOperationException(string.Format(_003C5d5fe6bf_002Dc7c1_002D4a84_002Da071_002Dc3f0d7110960_003ESR.Error_Invalid_Character_In_UserSecrets_Id, userSecretsId[num], num));
		}
		string environmentVariable = Environment.GetEnvironmentVariable("APPDATA");
		string text = environmentVariable ?? Environment.GetEnvironmentVariable("HOME") ?? Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) ?? Environment.GetFolderPath(Environment.SpecialFolder.UserProfile) ?? Environment.GetEnvironmentVariable("DOTNET_USER_SECRETS_FALLBACK_DIR");
		if (string.IsNullOrEmpty(text))
		{
			if (throwIfNoRoot)
			{
				throw new InvalidOperationException(_003C5d5fe6bf_002Dc7c1_002D4a84_002Da071_002Dc3f0d7110960_003ESR.Format(_003C5d5fe6bf_002Dc7c1_002D4a84_002Da071_002Dc3f0d7110960_003ESR.Error_Missing_UserSecretsLocation, "DOTNET_USER_SECRETS_FALLBACK_DIR"));
			}
			return string.Empty;
		}
		if (string.IsNullOrEmpty(environmentVariable))
		{
			return Path.Combine(text, ".microsoft", "usersecrets", userSecretsId, "secrets.json");
		}
		return Path.Combine(text, "Microsoft", "UserSecrets", userSecretsId, "secrets.json");
	}
}
