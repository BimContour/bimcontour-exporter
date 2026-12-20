using System.Collections.Generic;
using System.Text;
using Microsoft.Extensions.DependencyInjection.ServiceLookup;

namespace Microsoft.Extensions.DependencyInjection;

internal sealed class CallSiteJsonFormatter : CallSiteVisitor<CallSiteJsonFormatter.CallSiteFormatterContext, object?>
{
	internal struct CallSiteFormatterContext(StringBuilder builder, int offset, HashSet<ServiceCallSite> processedCallSites)
	{
		private readonly HashSet<ServiceCallSite> _processedCallSites = processedCallSites;

		private bool _firstItem = true;

		public int Offset { get; } = offset;

		public StringBuilder Builder { get; } = builder;

		public bool ShouldFormat(ServiceCallSite serviceCallSite)
		{
			return _processedCallSites.Add(serviceCallSite);
		}

		public CallSiteFormatterContext IncrementOffset()
		{
			CallSiteFormatterContext result = new CallSiteFormatterContext(Builder, Offset + 4, _processedCallSites);
			result._firstItem = true;
			return result;
		}

		public CallSiteFormatterContext StartObject()
		{
			Builder.Append('{');
			return IncrementOffset();
		}

		public void EndObject()
		{
			Builder.Append('}');
		}

		public void StartProperty(string name)
		{
			if (!_firstItem)
			{
				Builder.Append(',');
			}
			else
			{
				_firstItem = false;
			}
			Builder.Append('"').Append(name).Append("\":");
		}

		public void StartArrayItem()
		{
			if (!_firstItem)
			{
				Builder.Append(',');
			}
			else
			{
				_firstItem = false;
			}
		}

		public void WriteProperty(string name, object? value)
		{
			StartProperty(name);
			if (value != null)
			{
				Builder.Append(" \"").Append(value).Append('"');
			}
			else
			{
				Builder.Append("null");
			}
		}

		public CallSiteFormatterContext StartArray()
		{
			Builder.Append('[');
			return IncrementOffset();
		}

		public void EndArray()
		{
			Builder.Append(']');
		}
	}

	internal static readonly CallSiteJsonFormatter Instance = new CallSiteJsonFormatter();

	private CallSiteJsonFormatter()
	{
	}

	public string Format(ServiceCallSite callSite)
	{
		StringBuilder stringBuilder = new StringBuilder();
		CallSiteFormatterContext argument = new CallSiteFormatterContext(stringBuilder, 0, new HashSet<ServiceCallSite>());
		VisitCallSite(callSite, argument);
		return stringBuilder.ToString();
	}

	protected override object? VisitConstructor(ConstructorCallSite constructorCallSite, CallSiteFormatterContext argument)
	{
		argument.WriteProperty("implementationType", constructorCallSite.ImplementationType);
		if (constructorCallSite.ParameterCallSites.Length != 0)
		{
			argument.StartProperty("arguments");
			CallSiteFormatterContext argument2 = argument.StartArray();
			ServiceCallSite[] parameterCallSites = constructorCallSite.ParameterCallSites;
			foreach (ServiceCallSite callSite in parameterCallSites)
			{
				argument2.StartArrayItem();
				VisitCallSite(callSite, argument2);
			}
			argument.EndArray();
		}
		return null;
	}

	protected override object? VisitCallSiteMain(ServiceCallSite callSite, CallSiteFormatterContext argument)
	{
		if (argument.ShouldFormat(callSite))
		{
			CallSiteFormatterContext argument2 = argument.StartObject();
			argument2.WriteProperty("serviceType", callSite.ServiceType);
			argument2.WriteProperty("kind", callSite.Kind);
			argument2.WriteProperty("cache", callSite.Cache.Location);
			base.VisitCallSiteMain(callSite, argument2);
			argument.EndObject();
		}
		else
		{
			argument.StartObject().WriteProperty("ref", callSite.ServiceType);
			argument.EndObject();
		}
		return null;
	}

	protected override object? VisitConstant(ConstantCallSite constantCallSite, CallSiteFormatterContext argument)
	{
		argument.WriteProperty("value", constantCallSite.DefaultValue ?? "");
		return null;
	}

	protected override object? VisitServiceProvider(ServiceProviderCallSite serviceProviderCallSite, CallSiteFormatterContext argument)
	{
		return null;
	}

	protected override object? VisitIEnumerable(IEnumerableCallSite enumerableCallSite, CallSiteFormatterContext argument)
	{
		argument.WriteProperty("itemType", enumerableCallSite.ItemType);
		argument.WriteProperty("size", enumerableCallSite.ServiceCallSites.Length);
		if (enumerableCallSite.ServiceCallSites.Length != 0)
		{
			argument.StartProperty("items");
			CallSiteFormatterContext argument2 = argument.StartArray();
			ServiceCallSite[] serviceCallSites = enumerableCallSite.ServiceCallSites;
			foreach (ServiceCallSite callSite in serviceCallSites)
			{
				argument2.StartArrayItem();
				VisitCallSite(callSite, argument2);
			}
			argument.EndArray();
		}
		return null;
	}

	protected override object? VisitFactory(FactoryCallSite factoryCallSite, CallSiteFormatterContext argument)
	{
		argument.WriteProperty("method", factoryCallSite.Factory.Method);
		return null;
	}
}
