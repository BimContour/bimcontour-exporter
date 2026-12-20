using System;
using System.Collections.Generic;
using Volo.Abp.Localization;
using Volo.Abp.ObjectExtending.Modularity;
using Volo.Abp.Reflection;

namespace Volo.Abp.ObjectExtending;

internal class ObjectExtensionPropertyInfo : IHasNameWithLocalizableDisplayName, IBasicObjectExtensionPropertyInfo
{
	public class ExtensionPropertyUI
	{
		public int Order { get; set; }

		public ExtensionPropertyUICreateModal CreateModal { get; set; }

		public ExtensionPropertyUIEditModal EditModal { get; set; }

		public ExtensionPropertyUI()
		{
			CreateModal = new ExtensionPropertyUICreateModal();
			EditModal = new ExtensionPropertyUIEditModal();
		}
	}

	public class ExtensionPropertyUICreateModal
	{
		public bool IsVisible { get; set; } = true;

		public bool IsReadOnly { get; set; }
	}

	public class ExtensionPropertyUIEditModal
	{
		public bool IsVisible { get; set; } = true;

		public bool IsReadOnly { get; set; }
	}

	public ObjectExtensionInfo ObjectExtension { get; }

	public string Name { get; }

	public Type Type { get; }

	public List<Attribute> Attributes { get; }

	public List<Action<ObjectExtensionPropertyValidationContext>> Validators { get; }

	public ILocalizableString? DisplayName { get; set; }

	public bool? CheckPairDefinitionOnMapping { get; set; }

	public Dictionary<object, object> Configuration { get; }

	public object? DefaultValue { get; set; }

	public Func<object>? DefaultValueFactory { get; set; }

	public ExtensionPropertyLookupConfiguration Lookup { get; set; }

	public ExtensionPropertyUI UI { get; set; }

	public ExtensionPropertyPolicyConfiguration Policy { get; set; }

	public ObjectExtensionPropertyInfo(ObjectExtensionInfo objectExtension, Type type, string name)
	{
		ObjectExtension = Check.NotNull(objectExtension, "objectExtension");
		Type = Check.NotNull(type, "type");
		Name = Check.NotNull<string>(name, "name");
		Configuration = new Dictionary<object, object>();
		Attributes = new List<Attribute>();
		Validators = new List<Action<ObjectExtensionPropertyValidationContext>>();
		Attributes.AddRange(ExtensionPropertyHelper.GetDefaultAttributes(Type));
		DefaultValue = TypeHelper.GetDefaultValue(Type);
		Lookup = new ExtensionPropertyLookupConfiguration();
		UI = new ExtensionPropertyUI();
		Policy = new ExtensionPropertyPolicyConfiguration();
	}

	public object? GetDefaultValue()
	{
		return ExtensionPropertyHelper.GetDefaultValue(Type, DefaultValueFactory, DefaultValue);
	}
}
