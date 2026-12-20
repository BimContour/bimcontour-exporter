using System;

namespace Microsoft.Xaml.Behaviors;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
internal sealed class TypeConstraintAttribute : Attribute
{
	public Type Constraint { get; private set; }

	public TypeConstraintAttribute(Type constraint)
	{
		Constraint = constraint;
	}
}
