using System;

namespace Microsoft.Extensions.Configuration.UserSecrets;

[AttributeUsage(AttributeTargets.Assembly, Inherited = false, AllowMultiple = false)]
internal class UserSecretsIdAttribute : Attribute
{
	public string UserSecretsId { get; }

	public UserSecretsIdAttribute(string userSecretId)
	{
		if (string.IsNullOrEmpty(userSecretId))
		{
			throw new ArgumentException(_003C5d5fe6bf_002Dc7c1_002D4a84_002Da071_002Dc3f0d7110960_003ESR.Common_StringNullOrEmpty, "userSecretId");
		}
		UserSecretsId = userSecretId;
	}
}
