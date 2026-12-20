using System.Linq.Dynamic.Core.Tokenizer;

namespace System.Linq.Dynamic.Core.Extensions;

internal static class TokenIdExtensions
{
	internal static bool IsEqualityOperator(this TokenId tokenId)
	{
		if (tokenId == TokenId.Equal || tokenId == TokenId.ExclamationEqual || (uint)(tokenId - 30) <= 1u)
		{
			return true;
		}
		return false;
	}

	internal static bool IsComparisonOperator(this TokenId tokenId)
	{
		switch (tokenId)
		{
		case TokenId.LessThan:
		case TokenId.Equal:
		case TokenId.GreaterThan:
		case TokenId.ExclamationEqual:
		case TokenId.LessThanEqual:
		case TokenId.LessGreater:
		case TokenId.DoubleEqual:
		case TokenId.GreaterThanEqual:
			return true;
		default:
			return false;
		}
	}
}
