using System;
using System.Linq;

namespace CommunityToolkit.Mvvm.ComponentModel;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = true, Inherited = false)]
internal sealed class NotifyCanExecuteChangedForAttribute : Attribute
{
	public string[] CommandNames { get; }

	public NotifyCanExecuteChangedForAttribute(string commandName)
	{
		CommandNames = new string[1] { commandName };
	}

	public NotifyCanExecuteChangedForAttribute(string commandName, params string[] otherCommandNames)
	{
		CommandNames = new string[1] { commandName }.Concat(otherCommandNames).ToArray();
	}
}
