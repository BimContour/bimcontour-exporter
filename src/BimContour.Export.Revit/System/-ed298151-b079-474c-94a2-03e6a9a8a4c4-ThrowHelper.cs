using System.Diagnostics.CodeAnalysis;

namespace System;

internal static class _003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003EThrowHelper
{
	[_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003EDoesNotReturn]
	internal static void ThrowArgumentOutOfRangeException()
	{
		throw new ArgumentOutOfRangeException();
	}

	[_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003EDoesNotReturn]
	internal static void ThrowArgumentException_DestinationTooShort()
	{
		throw new ArgumentException(_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003ESR.Argument_DestinationTooShort, "destination");
	}

	[_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003EDoesNotReturn]
	internal static void ThrowArgumentException_CannotExtractScalar(_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003EExceptionArgument argument)
	{
		throw GetArgumentException(_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003EExceptionResource.Argument_CannotExtractScalar, argument);
	}

	[_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003EDoesNotReturn]
	internal static void ThrowArgumentOutOfRange_IndexMustBeLessException()
	{
		throw GetArgumentOutOfRangeException(_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003EExceptionArgument.index, _003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003EExceptionResource.ArgumentOutOfRange_IndexMustBeLess);
	}

	[_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003EDoesNotReturn]
	internal static void ThrowArgumentNullException(_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003EExceptionArgument argument)
	{
		throw new ArgumentNullException(GetArgumentName(argument));
	}

	[_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003EDoesNotReturn]
	internal static void ThrowArgumentOutOfRangeException(_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003EExceptionArgument argument)
	{
		throw new ArgumentOutOfRangeException(GetArgumentName(argument));
	}

	private static ArgumentOutOfRangeException GetArgumentOutOfRangeException(_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003EExceptionArgument argument, _003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003EExceptionResource resource)
	{
		return new ArgumentOutOfRangeException(GetArgumentName(argument), GetResourceString(resource));
	}

	private static ArgumentException GetArgumentException(_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003EExceptionResource resource, _003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003EExceptionArgument argument)
	{
		return new ArgumentException(GetResourceString(resource), GetArgumentName(argument));
	}

	private static string GetArgumentName(_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003EExceptionArgument argument)
	{
		return argument switch
		{
			_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003EExceptionArgument.ch => "ch", 
			_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003EExceptionArgument.culture => "culture", 
			_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003EExceptionArgument.index => "index", 
			_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003EExceptionArgument.input => "input", 
			_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003EExceptionArgument.value => "value", 
			_ => "", 
		};
	}

	private static string GetResourceString(_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003EExceptionResource resource)
	{
		return resource switch
		{
			_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003EExceptionResource.ArgumentOutOfRange_IndexMustBeLess => _003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003ESR.ArgumentOutOfRange_IndexMustBeLess, 
			_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003EExceptionResource.Argument_CannotExtractScalar => _003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003ESR.Argument_CannotExtractScalar, 
			_ => "", 
		};
	}
}
