using System;
using System.Diagnostics.CodeAnalysis;
using System.Diagnostics.Tracing;
using System.Linq.Expressions;

namespace Microsoft.Extensions.DependencyInjection;

internal static class DependencyInjectionEventSourceExtensions
{
	private sealed class NodeCountingVisitor : ExpressionVisitor
	{
		public int NodeCount { get; private set; }

		[return: _003Cd4240a81_002Dc42f_002D47d3_002Db303_002D6e07a720a12a_003ENotNullIfNotNull("e")]
		public override Expression Visit(Expression e)
		{
			base.Visit(e);
			NodeCount++;
			return e;
		}
	}

	public static void ExpressionTreeGenerated(this DependencyInjectionEventSource source, ServiceProvider provider, Type serviceType, Expression expression)
	{
		if (source.IsEnabled(EventLevel.Verbose, EventKeywords.All))
		{
			NodeCountingVisitor nodeCountingVisitor = new NodeCountingVisitor();
			nodeCountingVisitor.Visit(expression);
			source.ExpressionTreeGenerated(serviceType.ToString(), nodeCountingVisitor.NodeCount, provider.GetHashCode());
		}
	}
}
