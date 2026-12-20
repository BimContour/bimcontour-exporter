using System.Diagnostics.CodeAnalysis;

namespace System;

internal static class _003C827fbed1_002Def98_002D4bbe_002D9fdd_002Daec5b94fa338_003EThrowHelper
{
	[_003C827fbed1_002Def98_002D4bbe_002D9fdd_002Daec5b94fa338_003EDoesNotReturn]
	internal static void ThrowArgumentOutOfRangeException()
	{
		throw new ArgumentOutOfRangeException();
	}

	[_003C827fbed1_002Def98_002D4bbe_002D9fdd_002Daec5b94fa338_003EDoesNotReturn]
	internal static void ThrowArgumentException_DestinationTooShort()
	{
		throw new ArgumentException(_003C827fbed1_002Def98_002D4bbe_002D9fdd_002Daec5b94fa338_003ESR.Argument_DestinationTooShort, "destination");
	}

	[_003C827fbed1_002Def98_002D4bbe_002D9fdd_002Daec5b94fa338_003EDoesNotReturn]
	internal static void ThrowArgumentException_CannotExtractScalar(_003C827fbed1_002Def98_002D4bbe_002D9fdd_002Daec5b94fa338_003EExceptionArgument argument)
	{
		throw GetArgumentException(ExceptionResource.Argument_CannotExtractScalar, argument);
	}

	[_003C827fbed1_002Def98_002D4bbe_002D9fdd_002Daec5b94fa338_003EDoesNotReturn]
	internal static void ThrowArgumentOutOfRange_IndexMustBeLessException()
	{
		throw GetArgumentOutOfRangeException(_003C827fbed1_002Def98_002D4bbe_002D9fdd_002Daec5b94fa338_003EExceptionArgument.index, ExceptionResource.ArgumentOutOfRange_IndexMustBeLess);
	}

	[_003C827fbed1_002Def98_002D4bbe_002D9fdd_002Daec5b94fa338_003EDoesNotReturn]
	internal static void ThrowArgumentNullException(_003C827fbed1_002Def98_002D4bbe_002D9fdd_002Daec5b94fa338_003EExceptionArgument argument)
	{
		throw new ArgumentNullException(GetArgumentName(argument));
	}

	[_003C827fbed1_002Def98_002D4bbe_002D9fdd_002Daec5b94fa338_003EDoesNotReturn]
	internal static void ThrowArgumentOutOfRangeException(_003C827fbed1_002Def98_002D4bbe_002D9fdd_002Daec5b94fa338_003EExceptionArgument argument)
	{
		throw new ArgumentOutOfRangeException(GetArgumentName(argument));
	}

	private static ArgumentOutOfRangeException GetArgumentOutOfRangeException(_003C827fbed1_002Def98_002D4bbe_002D9fdd_002Daec5b94fa338_003EExceptionArgument argument, ExceptionResource resource)
	{
		return new ArgumentOutOfRangeException(GetArgumentName(argument), GetResourceString(resource));
	}

	private static ArgumentException GetArgumentException(ExceptionResource resource, _003C827fbed1_002Def98_002D4bbe_002D9fdd_002Daec5b94fa338_003EExceptionArgument argument)
	{
		return new ArgumentException(GetResourceString(resource), GetArgumentName(argument));
	}

	private static string GetArgumentName(_003C827fbed1_002Def98_002D4bbe_002D9fdd_002Daec5b94fa338_003EExceptionArgument argument)
	{
		return argument switch
		{
			_003C827fbed1_002Def98_002D4bbe_002D9fdd_002Daec5b94fa338_003EExceptionArgument.ch => "ch", 
			_003C827fbed1_002Def98_002D4bbe_002D9fdd_002Daec5b94fa338_003EExceptionArgument.culture => "culture", 
			_003C827fbed1_002Def98_002D4bbe_002D9fdd_002Daec5b94fa338_003EExceptionArgument.index => "index", 
			_003C827fbed1_002Def98_002D4bbe_002D9fdd_002Daec5b94fa338_003EExceptionArgument.input => "input", 
			_003C827fbed1_002Def98_002D4bbe_002D9fdd_002Daec5b94fa338_003EExceptionArgument.value => "value", 
			_ => "", 
		};
	}

	private static string GetResourceString(ExceptionResource resource)
	{
		return resource switch
		{
			ExceptionResource.ArgumentOutOfRange_IndexMustBeLess => _003C827fbed1_002Def98_002D4bbe_002D9fdd_002Daec5b94fa338_003ESR.ArgumentOutOfRange_IndexMustBeLess, 
			ExceptionResource.Argument_CannotExtractScalar => _003C827fbed1_002Def98_002D4bbe_002D9fdd_002Daec5b94fa338_003ESR.Argument_CannotExtractScalar, 
			_ => "", 
		};
	}
}
