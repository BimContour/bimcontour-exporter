using System;
using System.Diagnostics.CodeAnalysis;

namespace Microsoft.Extensions.Primitives;

internal static class ThrowHelper
{
	[_003Cb1f94a1c_002D6e99_002D4871_002D9dde_002D2264a4bfe89c_003EDoesNotReturn]
	internal static void ThrowArgumentNullException(ExceptionArgument argument)
	{
		throw new ArgumentNullException(GetArgumentName(argument));
	}

	[_003Cb1f94a1c_002D6e99_002D4871_002D9dde_002D2264a4bfe89c_003EDoesNotReturn]
	internal static void ThrowArgumentOutOfRangeException(ExceptionArgument argument)
	{
		throw new ArgumentOutOfRangeException(GetArgumentName(argument));
	}

	[_003Cb1f94a1c_002D6e99_002D4871_002D9dde_002D2264a4bfe89c_003EDoesNotReturn]
	internal static void ThrowArgumentException(ExceptionResource resource)
	{
		throw new ArgumentException(GetResourceText(resource));
	}

	[_003Cb1f94a1c_002D6e99_002D4871_002D9dde_002D2264a4bfe89c_003EDoesNotReturn]
	internal static void ThrowInvalidOperationException(ExceptionResource resource)
	{
		throw new InvalidOperationException(GetResourceText(resource));
	}

	[_003Cb1f94a1c_002D6e99_002D4871_002D9dde_002D2264a4bfe89c_003EDoesNotReturn]
	internal static void ThrowInvalidOperationException(ExceptionResource resource, params object[] args)
	{
		throw new InvalidOperationException(string.Format(GetResourceText(resource), args));
	}

	internal static ArgumentNullException GetArgumentNullException(ExceptionArgument argument)
	{
		return new ArgumentNullException(GetArgumentName(argument));
	}

	internal static ArgumentOutOfRangeException GetArgumentOutOfRangeException(ExceptionArgument argument)
	{
		return new ArgumentOutOfRangeException(GetArgumentName(argument));
	}

	internal static ArgumentException GetArgumentException(ExceptionResource resource)
	{
		return new ArgumentException(GetResourceText(resource));
	}

	private static string GetResourceText(ExceptionResource resource)
	{
		return resource switch
		{
			ExceptionResource.Argument_InvalidOffsetLength => _003Cb1f94a1c_002D6e99_002D4871_002D9dde_002D2264a4bfe89c_003ESR.Argument_InvalidOffsetLength, 
			ExceptionResource.Argument_InvalidOffsetLengthStringSegment => _003Cb1f94a1c_002D6e99_002D4871_002D9dde_002D2264a4bfe89c_003ESR.Argument_InvalidOffsetLengthStringSegment, 
			ExceptionResource.Capacity_CannotChangeAfterWriteStarted => _003Cb1f94a1c_002D6e99_002D4871_002D9dde_002D2264a4bfe89c_003ESR.Capacity_CannotChangeAfterWriteStarted, 
			ExceptionResource.Capacity_NotEnough => _003Cb1f94a1c_002D6e99_002D4871_002D9dde_002D2264a4bfe89c_003ESR.Capacity_NotEnough, 
			ExceptionResource.Capacity_NotUsedEntirely => _003Cb1f94a1c_002D6e99_002D4871_002D9dde_002D2264a4bfe89c_003ESR.Capacity_NotUsedEntirely, 
			_ => "", 
		};
	}

	private static string GetArgumentName(ExceptionArgument argument)
	{
		return argument.ToString();
	}
}
