using System;

namespace Microsoft.Extensions.Configuration;

internal sealed class BindingPoint
{
	private readonly Func<object> _initialValueProvider;

	private object _initialValue;

	private object _setValue;

	private bool _valueSet;

	public bool IsReadOnly { get; }

	public bool HasNewValue
	{
		get
		{
			if (IsReadOnly)
			{
				return false;
			}
			if (_valueSet)
			{
				return true;
			}
			Type type = _initialValue?.GetType();
			if ((object)type != null && type.IsValueType)
			{
				return !type.IsPrimitive;
			}
			return false;
		}
	}

	public object Value
	{
		get
		{
			object obj;
			if (!_valueSet)
			{
				obj = _initialValue;
				if (obj == null)
				{
					return _initialValue = _initialValueProvider?.Invoke();
				}
			}
			else
			{
				obj = _setValue;
			}
			return obj;
		}
	}

	public BindingPoint(object initialValue = null, bool isReadOnly = false)
	{
		_initialValue = initialValue;
		IsReadOnly = isReadOnly;
	}

	public BindingPoint(Func<object> initialValueProvider, bool isReadOnly)
	{
		_initialValueProvider = initialValueProvider;
		IsReadOnly = isReadOnly;
	}

	public void SetValue(object newValue)
	{
		_setValue = newValue;
		_valueSet = true;
	}

	public void TrySetValue(object newValue)
	{
		if (!IsReadOnly)
		{
			SetValue(newValue);
		}
	}
}
