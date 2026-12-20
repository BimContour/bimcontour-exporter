using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq.Dynamic.Core.Config;
using System.Linq.Dynamic.Core.Exceptions;
using System.Linq.Dynamic.Core.Extensions;
using System.Linq.Dynamic.Core.Parser.SupportedMethods;
using System.Linq.Dynamic.Core.Parser.SupportedOperands;
using System.Linq.Dynamic.Core.Tokenizer;
using System.Linq.Dynamic.Core.TypeConverters;
using System.Linq.Dynamic.Core.Validation;
using System.Linq.Expressions;
using System.Reflection;
using AnyOfTypes;

namespace System.Linq.Dynamic.Core.Parser;

internal class ExpressionParser
{
	private static readonly string[] OutKeywords = new string[2] { "out", "$out" };

	private const string DiscardVariable = "_";

	private const string MethodOrderBy = "OrderBy";

	private const string MethodOrderByDescending = "OrderByDescending";

	private const string MethodThenBy = "ThenBy";

	private const string MethodThenByDescending = "ThenByDescending";

	private readonly ParsingConfig _parsingConfig;

	private readonly MethodFinder _methodFinder;

	private readonly IKeywordsHelper _keywordsHelper;

	private readonly TextParser _textParser;

	private readonly NumberParser _numberParser;

	private readonly IExpressionHelper _expressionHelper;

	private readonly ConstantExpressionHelper _constantExpressionHelper;

	private readonly ITypeFinder _typeFinder;

	private readonly ITypeConverterFactory _typeConverterFactory;

	private readonly Dictionary<string, object> _internals = new Dictionary<string, object>();

	private readonly Dictionary<string, object?> _symbols;

	private readonly bool _usedForOrderBy;

	private IDictionary<string, object>? _externals;

	private ParameterExpression? _it;

	private ParameterExpression? _parent;

	private ParameterExpression? _root;

	private Type? _resultType;

	private bool _createParameterCtor;

	public string ItName { get; private set; } = "it";

	public string LastLambdaItName { get; private set; } = "it";

	public ExpressionParser(ParameterExpression[]? parameters, string expression, object?[]? values, ParsingConfig? parsingConfig)
		: this(parameters, expression, values, parsingConfig, usedForOrderBy: false)
	{
	}

	public ExpressionParser(ParameterExpression[]? parameters, string expression, object?[]? values, ParsingConfig? parsingConfig, bool usedForOrderBy)
	{
		Check.NotEmpty(expression, "expression");
		_usedForOrderBy = usedForOrderBy;
		_symbols = new Dictionary<string, object>((parsingConfig != null && parsingConfig.IsCaseSensitive) ? StringComparer.Ordinal : StringComparer.OrdinalIgnoreCase);
		_parsingConfig = parsingConfig ?? ParsingConfig.Default;
		_keywordsHelper = new KeywordsHelper(_parsingConfig);
		_textParser = new TextParser(_parsingConfig, expression);
		_numberParser = new NumberParser(parsingConfig);
		_expressionHelper = new ExpressionHelper(_parsingConfig);
		_methodFinder = new MethodFinder(_parsingConfig, _expressionHelper);
		_typeFinder = new TypeFinder(_parsingConfig, _keywordsHelper);
		_typeConverterFactory = new TypeConverterFactory(_parsingConfig);
		_constantExpressionHelper = ConstantExpressionHelperFactory.GetInstance(_parsingConfig);
		if (parameters != null)
		{
			ProcessParameters(parameters);
		}
		if (values != null)
		{
			ProcessValues(values);
		}
	}

	private void ProcessParameters(ParameterExpression[] parameters)
	{
		foreach (ParameterExpression item in parameters.Where((ParameterExpression p) => !string.IsNullOrEmpty(p.Name)))
		{
			AddSymbol(item.Name, item);
		}
		if (parameters.Length == 1)
		{
			_parent = _it;
			_it = parameters[0];
			if (_root == null)
			{
				_root = _it;
			}
		}
	}

	private void ProcessValues(object?[] values)
	{
		for (int i = 0; i < values.Length; i++)
		{
			object obj = values[i];
			if (i == values.Length - 1 && obj is IDictionary<string, object> externals)
			{
				_externals = externals;
			}
			else
			{
				AddSymbol("@" + i.ToString(CultureInfo.InvariantCulture), obj);
			}
		}
	}

	private void AddSymbol(string name, object? value)
	{
		if (_symbols.ContainsKey(name))
		{
			throw ParseError("The identifier '{0}' was defined more than once", name);
		}
		_symbols.Add(name, value);
	}

	public Expression Parse(Type? resultType, bool createParameterCtor = true)
	{
		_resultType = resultType;
		_createParameterCtor = createParameterCtor;
		int pos = _textParser.CurrentToken.Pos;
		Expression expression = ParseConditionalOperator();
		if (resultType != null && (expression = _parsingConfig.ExpressionPromoter.Promote(expression, resultType, exact: true, convertExpression: false)) == null)
		{
			throw ParseError(pos, "Expression of type '{0}' expected", TypeHelper.GetTypeName(resultType));
		}
		_textParser.ValidateToken(TokenId.End, "Syntax error");
		return expression;
	}

	private Expression ParseOutKeyword()
	{
		if (_textParser.CurrentToken.Id == TokenId.Identifier && OutKeywords.Contains(_textParser.CurrentToken.Text))
		{
			_textParser.NextToken();
			string text = _textParser.CurrentToken.Text;
			if (text != "_")
			{
				throw ParseError(_textParser.CurrentToken.Pos, "When using an out variable, a discard '_' is required.");
			}
			_textParser.NextToken();
			return Expression.Parameter(typeof(object).MakeByRefType(), text);
		}
		return ParseConditionalOperator();
	}

	internal IList<DynamicOrdering> ParseOrdering(bool forceThenBy = false)
	{
		List<DynamicOrdering> list = new List<DynamicOrdering>();
		while (true)
		{
			Expression selector = ParseConditionalOperator();
			bool flag = true;
			if (TokenIsIdentifier("asc") || TokenIsIdentifier("ascending"))
			{
				_textParser.NextToken();
			}
			else if (TokenIsIdentifier("desc") || TokenIsIdentifier("descending"))
			{
				_textParser.NextToken();
				flag = false;
			}
			string methodName;
			if (!forceThenBy && list.Count <= 0)
			{
				methodName = (flag ? "OrderBy" : "OrderByDescending");
			}
			else
			{
				methodName = (flag ? "ThenBy" : "ThenByDescending");
			}
			list.Add(new DynamicOrdering(selector, flag, methodName));
			if (_textParser.CurrentToken.Id != TokenId.Comma)
			{
				break;
			}
			_textParser.NextToken();
		}
		_textParser.ValidateToken(TokenId.End, "Syntax error");
		return list;
	}

	private Expression ParseConditionalOperator()
	{
		int pos = _textParser.CurrentToken.Pos;
		Expression expression = ParseNullCoalescingOperator();
		if (_textParser.CurrentToken.Id == TokenId.Question)
		{
			_textParser.NextToken();
			Expression expressionIfTrue = ParseConditionalOperator();
			_textParser.ValidateToken(TokenId.Colon, "':' expected");
			_textParser.NextToken();
			Expression expressionIfFalse = ParseConditionalOperator();
			expression = GenerateConditional(expression, expressionIfTrue, expressionIfFalse, nullPropagating: false, pos);
		}
		return expression;
	}

	private Expression ParseNullCoalescingOperator()
	{
		Expression expression = ParseLambdaOperator();
		if (_textParser.CurrentToken.Id == TokenId.NullCoalescing)
		{
			_textParser.NextToken();
			Expression right = ParseConditionalOperator();
			expression = Expression.Coalesce(expression, right);
		}
		return expression;
	}

	private Expression ParseLambdaOperator()
	{
		Expression expression = ParseOrOperator();
		if (_textParser.CurrentToken.Id == TokenId.Lambda && _it?.Type == expression.Type)
		{
			_textParser.NextToken();
			TokenId id = _textParser.CurrentToken.Id;
			if ((id == TokenId.Identifier || id == TokenId.OpenParen) ? true : false)
			{
				return Expression.Lambda(ParseConditionalOperator(), (ParameterExpression)expression);
			}
			_textParser.ValidateToken(TokenId.OpenParen, "'(' expected");
		}
		return expression;
	}

	private Expression ParseOrOperator()
	{
		Expression left = ParseAndOperator();
		while (_textParser.CurrentToken.Id == TokenId.DoubleBar)
		{
			Token currentToken = _textParser.CurrentToken;
			_textParser.NextToken();
			Expression right = ParseAndOperator();
			CheckAndPromoteOperands(typeof(ILogicalSignatures), currentToken.Id, currentToken.Text, ref left, ref right, currentToken.Pos);
			left = Expression.OrElse(left, right);
		}
		return left;
	}

	private Expression ParseAndOperator()
	{
		Expression left = ParseIn();
		while (_textParser.CurrentToken.Id == TokenId.DoubleAmpersand)
		{
			Token currentToken = _textParser.CurrentToken;
			_textParser.NextToken();
			Expression right = ParseIn();
			CheckAndPromoteOperands(typeof(ILogicalSignatures), currentToken.Id, currentToken.Text, ref left, ref right, currentToken.Pos);
			left = Expression.AndAlso(left, right);
		}
		return left;
	}

	private Expression ParseIn()
	{
		Expression left = ParseLogicalAndOrOperator();
		Expression expression = left;
		Token token;
		while (_textParser.TryGetToken(new string[3] { "in", "not_in", "not" }, new TokenId[1] { TokenId.Exclamation }, out token))
		{
			bool flag = false;
			if (token.Text == "not_in")
			{
				flag = true;
			}
			else if (token.Text == "not" || token.Id == TokenId.Exclamation)
			{
				flag = true;
				_textParser.NextToken();
				if (!TokenIsIdentifier("in"))
				{
					throw ParseError(token.Pos, "{0} expected", "in");
				}
			}
			_textParser.NextToken();
			if (_textParser.CurrentToken.Id == TokenId.OpenParen)
			{
				while (_textParser.CurrentToken.Id != TokenId.CloseParen)
				{
					_textParser.NextToken();
					Expression right = ParseUnary();
					if (TypeHelper.GetNonNullableType(left.Type).GetTypeInfo().IsEnum)
					{
						ConstantExpression value;
						if (right is ConstantExpression constantExpr)
						{
							right = ParseEnumToConstantExpression(token.Pos, left.Type, constantExpr);
						}
						else if (_expressionHelper.TryUnwrapAsConstantExpression(right, out value))
						{
							right = ParseEnumToConstantExpression(token.Pos, left.Type, value);
						}
					}
					else if (left.Type != right.Type)
					{
						CheckAndPromoteOperands(typeof(IEqualitySignatures), TokenId.DoubleEqual, "==", ref left, ref right, token.Pos);
					}
					expression = ((!(expression.Type != typeof(bool))) ? Expression.OrElse(expression, _expressionHelper.GenerateEqual(left, right)) : _expressionHelper.GenerateEqual(left, right));
					if (_textParser.CurrentToken.Id == TokenId.End)
					{
						throw ParseError(token.Pos, "')' or ',' expected");
					}
				}
				_textParser.NextToken();
			}
			else
			{
				if (_textParser.CurrentToken.Id != TokenId.Identifier)
				{
					throw ParseError(token.Pos, "'(' or Identifier expected");
				}
				Expression expression2 = ParsePrimary();
				if (!typeof(IEnumerable).IsAssignableFrom(expression2.Type))
				{
					throw ParseError(_textParser.CurrentToken.Pos, "Identifier implementing interface '{0}' expected", typeof(IEnumerable));
				}
				Type[] typeArguments = new Type[1] { left.Type };
				Expression[] arguments = new Expression[2] { expression2, left };
				expression = Expression.Call(typeof(Enumerable), "Contains", typeArguments, arguments);
			}
			if (flag)
			{
				expression = Expression.Not(expression);
			}
		}
		return expression;
	}

	private Expression ParseLogicalAndOrOperator()
	{
		Expression left = ParseComparisonOperator();
		Type type = left.Type;
		bool flag = true;
		int num = 0;
		while (true)
		{
			TokenId id = _textParser.CurrentToken.Id;
			if ((id != TokenId.Ampersand && id != TokenId.Bar) || 1 == 0)
			{
				break;
			}
			Token currentToken = _textParser.CurrentToken;
			_textParser.NextToken();
			Expression right = ParseComparisonOperator();
			if (left.Type.GetTypeInfo().IsEnum)
			{
				left = Expression.Convert(left, Enum.GetUnderlyingType(left.Type));
			}
			if (right.Type.GetTypeInfo().IsEnum)
			{
				right = Expression.Convert(right, Enum.GetUnderlyingType(right.Type));
			}
			switch (currentToken.Id)
			{
			case TokenId.Ampersand:
			{
				if (left.Type == typeof(string) && left.NodeType == ExpressionType.Constant && int.TryParse((string)((ConstantExpression)left).Value, out var result) && TypeHelper.IsNumericType(right.Type))
				{
					left = Expression.Constant(result);
				}
				else if (right.Type == typeof(string) && right.NodeType == ExpressionType.Constant && int.TryParse((string)((ConstantExpression)right).Value, out result) && TypeHelper.IsNumericType(left.Type))
				{
					right = Expression.Constant(result);
				}
				if (left.Type == typeof(string) || right.Type == typeof(string))
				{
					left = _expressionHelper.GenerateStringConcat(left, right);
					break;
				}
				flag &= _expressionHelper.ConvertNumericTypeToBiggestCommonTypeForBinaryOperator(ref left, ref right);
				left = Expression.And(left, right);
				break;
			}
			case TokenId.Bar:
				flag &= _expressionHelper.ConvertNumericTypeToBiggestCommonTypeForBinaryOperator(ref left, ref right);
				left = Expression.Or(left, right);
				break;
			}
			num++;
		}
		if (((num > 0) & flag) && type.GetTypeInfo().IsEnum)
		{
			return Expression.Convert(left, type);
		}
		return left;
	}

	private Expression ParseComparisonOperator()
	{
		Expression left = ParseShiftOperator();
		while (_textParser.CurrentToken.Id.IsComparisonOperator())
		{
			Token currentToken = _textParser.CurrentToken;
			_textParser.NextToken();
			Expression right = ParseShiftOperator();
			bool flag = currentToken.Id.IsEqualityOperator();
			string value5;
			string value6;
			TypeConverter converter;
			if (flag && ((!left.Type.GetTypeInfo().IsValueType && !right.Type.GetTypeInfo().IsValueType) || (left.Type == typeof(Guid) && right.Type == typeof(Guid))))
			{
				if (!Constants.IsNull(left) && !Constants.IsNull(right) && left.Type != right.Type && ((!(left.Type == typeof(object)) && !(right.Type == typeof(object))) || !_expressionHelper.TryConvertTypes(ref left, ref right)))
				{
					if (left.Type.IsAssignableFrom(right.Type) || HasImplicitConversion(right.Type, left.Type))
					{
						right = Expression.Convert(right, left.Type);
					}
					else
					{
						if (!right.Type.IsAssignableFrom(left.Type) && !HasImplicitConversion(left.Type, right.Type))
						{
							throw IncompatibleOperandsError(currentToken.Text, left, right, currentToken.Pos);
						}
						left = Expression.Convert(left, right.Type);
					}
				}
			}
			else if (TypeHelper.IsEnumType(left.Type) || TypeHelper.IsEnumType(right.Type))
			{
				if (left.Type != right.Type)
				{
					Expression expression;
					if ((expression = _parsingConfig.ExpressionPromoter.Promote(right, left.Type, exact: true, convertExpression: false)) != null)
					{
						right = expression;
					}
					else if ((expression = _parsingConfig.ExpressionPromoter.Promote(left, right.Type, exact: true, convertExpression: false)) != null)
					{
						left = expression;
					}
					else if (TypeHelper.IsEnumType(left.Type))
					{
						ConstantExpression value;
						if (right is ConstantExpression constantExpr)
						{
							right = ParseEnumToConstantExpression(currentToken.Pos, left.Type, constantExpr);
						}
						else if (_expressionHelper.TryUnwrapAsConstantExpression(right, out value))
						{
							right = ParseEnumToConstantExpression(currentToken.Pos, left.Type, value);
						}
					}
					else
					{
						if (!TypeHelper.IsEnumType(right.Type))
						{
							throw IncompatibleOperandsError(currentToken.Text, left, right, currentToken.Pos);
						}
						ConstantExpression value2;
						if (left is ConstantExpression constantExpr2)
						{
							left = ParseEnumToConstantExpression(currentToken.Pos, right.Type, constantExpr2);
						}
						else if (_expressionHelper.TryUnwrapAsConstantExpression(left, out value2))
						{
							left = ParseEnumToConstantExpression(currentToken.Pos, right.Type, value2);
						}
					}
				}
			}
			else if (right is ConstantExpression { Value: string value3 } && (converter = _typeConverterFactory.GetConverter(left.Type)) != null && converter.CanConvertFrom(right.Type))
			{
				right = Expression.Constant(converter.ConvertFromInvariantString(value3), left.Type);
			}
			else if (left is ConstantExpression { Value: string value4 } && (converter = _typeConverterFactory.GetConverter(right.Type)) != null && converter.CanConvertFrom(left.Type))
			{
				left = Expression.Constant(converter.ConvertFromInvariantString(value4), right.Type);
			}
			else if (_expressionHelper.TryUnwrapAsValue<string>(right, out value5) && (converter = _typeConverterFactory.GetConverter(left.Type)) != null && converter.CanConvertFrom(right.Type))
			{
				right = Expression.Constant(converter.ConvertFromInvariantString(value5), left.Type);
			}
			else if (_expressionHelper.TryUnwrapAsValue<string>(left, out value6) && (converter = _typeConverterFactory.GetConverter(right.Type)) != null && converter.CanConvertFrom(left.Type))
			{
				left = Expression.Constant(converter.ConvertFromInvariantString(value6), right.Type);
			}
			else
			{
				bool flag2 = false;
				if (left.Type == right.Type)
				{
					IEnumerable<Type> source = from x in left.Type.GetInterfaces()
						where x.GetTypeInfo().IsGenericType
						select x;
					flag2 = ((!flag) ? source.Any((Type x) => x.GetGenericTypeDefinition() == typeof(IComparable<>)) : source.Any((Type x) => x.GetGenericTypeDefinition() == typeof(IEquatable<>)));
				}
				if (!flag2)
				{
					if ((TypeHelper.IsClass(left.Type) || TypeHelper.IsStruct(left.Type)) && right is ConstantExpression)
					{
						if (HasImplicitConversion(left.Type, right.Type))
						{
							left = Expression.Convert(left, right.Type);
						}
						else if (HasImplicitConversion(right.Type, left.Type))
						{
							right = Expression.Convert(right, left.Type);
						}
					}
					else if ((TypeHelper.IsClass(right.Type) || TypeHelper.IsStruct(right.Type)) && left is ConstantExpression)
					{
						if (HasImplicitConversion(right.Type, left.Type))
						{
							right = Expression.Convert(right, left.Type);
						}
						else if (HasImplicitConversion(left.Type, right.Type))
						{
							left = Expression.Convert(left, right.Type);
						}
					}
					else
					{
						CheckAndPromoteOperands(flag ? typeof(IEqualitySignatures) : typeof(IRelationalSignatures), currentToken.Id, currentToken.Text, ref left, ref right, currentToken.Pos);
					}
				}
			}
			switch (currentToken.Id)
			{
			case TokenId.Equal:
			case TokenId.DoubleEqual:
				left = _expressionHelper.GenerateEqual(left, right);
				break;
			case TokenId.ExclamationEqual:
			case TokenId.LessGreater:
				left = _expressionHelper.GenerateNotEqual(left, right);
				break;
			case TokenId.GreaterThan:
				left = _expressionHelper.GenerateGreaterThan(left, right);
				break;
			case TokenId.GreaterThanEqual:
				left = _expressionHelper.GenerateGreaterThanEqual(left, right);
				break;
			case TokenId.LessThan:
				left = _expressionHelper.GenerateLessThan(left, right);
				break;
			case TokenId.LessThanEqual:
				left = _expressionHelper.GenerateLessThanEqual(left, right);
				break;
			}
		}
		return left;
	}

	private static bool HasImplicitConversion(Type baseType, Type targetType)
	{
		if ((from mi in baseType.GetMethods(BindingFlags.Static | BindingFlags.Public)
			where mi.Name == "op_Implicit" && mi.ReturnType == targetType
			select mi).Any((MethodInfo mi) => mi.GetParameters().FirstOrDefault()?.ParameterType == baseType))
		{
			return true;
		}
		return (from mi in targetType.GetMethods(BindingFlags.Static | BindingFlags.Public)
			where mi.Name == "op_Implicit" && mi.ReturnType == targetType
			select mi).Any((MethodInfo mi) => mi.GetParameters().FirstOrDefault()?.ParameterType == baseType);
	}

	private static ConstantExpression ParseEnumToConstantExpression(int pos, Type leftType, ConstantExpression constantExpr)
	{
		return Expression.Constant(ParseConstantExpressionToEnum(pos, leftType, constantExpr), leftType);
	}

	private static object ParseConstantExpressionToEnum(int pos, Type leftType, ConstantExpression constantExpr)
	{
		try
		{
			if (constantExpr.Value is string value)
			{
				return Enum.Parse(TypeHelper.GetNonNullableType(leftType), value, ignoreCase: true);
			}
		}
		catch
		{
			throw ParseError(pos, "Expression of type '{0}' expected", leftType);
		}
		try
		{
			return Enum.ToObject(TypeHelper.GetNonNullableType(leftType), constantExpr.Value);
		}
		catch
		{
			throw ParseError(pos, "Expression of type '{0}' expected", leftType);
		}
	}

	private Expression ParseShiftOperator()
	{
		Expression left = ParseAdditive();
		while (_textParser.CurrentToken.Id == TokenId.DoubleLessThan || _textParser.CurrentToken.Id == TokenId.DoubleGreaterThan)
		{
			Token currentToken = _textParser.CurrentToken;
			_textParser.NextToken();
			Expression right = ParseAdditive();
			switch (currentToken.Id)
			{
			case TokenId.DoubleLessThan:
				CheckAndPromoteOperands(typeof(IShiftSignatures), currentToken.Id, currentToken.Text, ref left, ref right, currentToken.Pos);
				left = Expression.LeftShift(left, right);
				break;
			case TokenId.DoubleGreaterThan:
				CheckAndPromoteOperands(typeof(IShiftSignatures), currentToken.Id, currentToken.Text, ref left, ref right, currentToken.Pos);
				left = Expression.RightShift(left, right);
				break;
			}
		}
		return left;
	}

	private Expression ParseAdditive()
	{
		Expression left = ParseArithmetic();
		while (true)
		{
			TokenId id = _textParser.CurrentToken.Id;
			if ((id != TokenId.Plus && id != TokenId.Minus) || 1 == 0)
			{
				break;
			}
			Token currentToken = _textParser.CurrentToken;
			_textParser.NextToken();
			Expression right = ParseArithmetic();
			switch (currentToken.Id)
			{
			case TokenId.Plus:
				if (left.Type == typeof(string) || right.Type == typeof(string))
				{
					left = _expressionHelper.GenerateStringConcat(left, right);
					break;
				}
				CheckAndPromoteOperands(typeof(IAddSignatures), currentToken.Id, currentToken.Text, ref left, ref right, currentToken.Pos);
				left = _expressionHelper.GenerateAdd(left, right);
				break;
			case TokenId.Minus:
				CheckAndPromoteOperands(typeof(ISubtractSignatures), currentToken.Id, currentToken.Text, ref left, ref right, currentToken.Pos);
				left = _expressionHelper.GenerateSubtract(left, right);
				break;
			}
		}
		return left;
	}

	private Expression ParseArithmetic()
	{
		Expression left = ParseUnary();
		while (true)
		{
			TokenId id = _textParser.CurrentToken.Id;
			bool flag = ((id == TokenId.Percent || id == TokenId.Asterisk || id == TokenId.Slash) ? true : false);
			if (!flag && !TokenIsIdentifier("mod"))
			{
				break;
			}
			Token currentToken = _textParser.CurrentToken;
			_textParser.NextToken();
			Expression right = ParseUnary();
			CheckAndPromoteOperands(typeof(IArithmeticSignatures), currentToken.Id, currentToken.Text, ref left, ref right, currentToken.Pos);
			switch (currentToken.Id)
			{
			case TokenId.Asterisk:
				left = Expression.Multiply(left, right);
				break;
			case TokenId.Slash:
				left = Expression.Divide(left, right);
				break;
			case TokenId.Identifier:
			case TokenId.Percent:
				left = Expression.Modulo(left, right);
				break;
			}
		}
		return left;
	}

	private Expression ParseUnary()
	{
		if (_textParser.CurrentToken.Id == TokenId.Minus || _textParser.CurrentToken.Id == TokenId.Exclamation || TokenIsIdentifier("not"))
		{
			Token currentToken = _textParser.CurrentToken;
			_textParser.NextToken();
			bool flag = currentToken.Id == TokenId.Minus;
			if (flag)
			{
				TokenId id = _textParser.CurrentToken.Id;
				bool flag2 = (uint)(id - 4) <= 1u;
				flag = flag2;
			}
			if (flag)
			{
				_textParser.CurrentToken.Text = "-" + _textParser.CurrentToken.Text;
				_textParser.CurrentToken.Pos = currentToken.Pos;
				return ParsePrimary();
			}
			Expression expr = ParseUnary();
			if (currentToken.Id == TokenId.Minus)
			{
				CheckAndPromoteOperand(typeof(INegationSignatures), currentToken.Text, ref expr, currentToken.Pos);
				return Expression.Negate(expr);
			}
			CheckAndPromoteOperand(typeof(INotSignatures), currentToken.Text, ref expr, currentToken.Pos);
			return Expression.Not(expr);
		}
		return ParsePrimary();
	}

	private Expression ParsePrimary()
	{
		Expression argument = ParsePrimaryStart();
		_expressionHelper.WrapConstantExpression(ref argument);
		while (true)
		{
			if (_textParser.CurrentToken.Id == TokenId.Dot)
			{
				_textParser.NextToken();
				argument = ParseMemberAccess(null, argument);
				continue;
			}
			if (_textParser.CurrentToken.Id == TokenId.NullPropagation)
			{
				throw new NotSupportedException("An expression tree lambda may not contain a null propagating operator. Use the 'np()' or 'np(...)' (null-propagation) function instead.");
			}
			if (_textParser.CurrentToken.Id != TokenId.OpenBracket)
			{
				break;
			}
			argument = ParseElementAccess(argument);
		}
		return argument;
	}

	private Expression ParsePrimaryStart()
	{
		return _textParser.CurrentToken.Id switch
		{
			TokenId.Identifier => ParseIdentifier(), 
			TokenId.StringLiteral => ParseStringLiteralAsStringExpressionOrTypeExpression(), 
			TokenId.IntegerLiteral => ParseIntegerLiteral(), 
			TokenId.RealLiteral => ParseRealLiteral(), 
			TokenId.OpenParen => ParseParenExpression(), 
			_ => throw ParseError("Expression expected"), 
		};
	}

	private Expression ParseStringLiteralAsStringExpressionOrTypeExpression()
	{
		TextParser textParser = _textParser.Clone();
		textParser.NextToken();
		bool forceParseAsString = true;
		if (textParser.CurrentToken.Id == TokenId.OpenParen)
		{
			forceParseAsString = false;
		}
		else if (textParser.CurrentToken.Id == TokenId.Question)
		{
			textParser.NextToken();
			if (textParser.CurrentToken.Id == TokenId.OpenParen)
			{
				forceParseAsString = false;
			}
		}
		AnyOf<Expression, Type> anyOf = ParseStringLiteral(forceParseAsString);
		if (!anyOf.IsFirst)
		{
			return ParseTypeAccess(anyOf.Second, getNext: false);
		}
		return anyOf.First;
	}

	private AnyOf<Expression, Type> ParseStringLiteral(bool forceParseAsString)
	{
		_textParser.ValidateToken(TokenId.StringLiteral);
		string text = _textParser.CurrentToken.Text;
		string text2 = ParseStringAndEscape(text);
		if (_textParser.CurrentToken.Text[0] == '\'')
		{
			if (text2.Length > 1)
			{
				throw ParseError("Character literal must contain exactly one character");
			}
			_textParser.NextToken();
			return _constantExpressionHelper.CreateLiteral(text2[0], text2);
		}
		_textParser.NextToken();
		if (_parsingConfig.SupportCastingToFullyQualifiedTypeAsString && !forceParseAsString && text2.Length > 2 && text2.Contains('.') && _typeFinder.TryFindTypeByName(text2, null, forceUseCustomTypeProvider: false, out Type type))
		{
			return type;
		}
		while (_textParser.CurrentToken.Id == TokenId.StringLiteral)
		{
			text += _textParser.CurrentToken.Text;
			_textParser.NextToken();
		}
		text2 = ParseStringAndEscape(text);
		return _constantExpressionHelper.CreateLiteral(text2, text2);
	}

	private string ParseStringAndEscape(string text)
	{
		if (_parsingConfig.StringLiteralParsing != StringLiteralParsingType.EscapeDoubleQuoteByTwoDoubleQuotes)
		{
			return StringParser.ParseStringAndUnescape(text, _textParser.CurrentToken.Pos);
		}
		return StringParser.ParseStringAndUnescapeTwoDoubleQuotesByASingleDoubleQuote(text, _textParser.CurrentToken.Pos);
	}

	private Expression ParseIntegerLiteral()
	{
		_textParser.ValidateToken(TokenId.IntegerLiteral);
		string text = _textParser.CurrentToken.Text;
		int pos = _textParser.CurrentToken.Pos;
		Expression result = _numberParser.ParseIntegerLiteral(pos, text);
		_textParser.NextToken();
		return result;
	}

	private Expression ParseRealLiteral()
	{
		_textParser.ValidateToken(TokenId.RealLiteral);
		string text = _textParser.CurrentToken.Text;
		_textParser.NextToken();
		return _numberParser.ParseRealLiteral(text, text[text.Length - 1], stripQualifier: true);
	}

	private Expression ParseParenExpression()
	{
		_textParser.ValidateToken(TokenId.OpenParen, "'(' expected");
		_textParser.NextToken();
		Expression result = ParseConditionalOperator();
		_textParser.ValidateToken(TokenId.CloseParen, "')' or operator expected");
		_textParser.NextToken();
		return result;
	}

	private Expression ParseIdentifier()
	{
		_textParser.ValidateToken(TokenId.Identifier);
		bool flag = _keywordsHelper.TryGetValue(_textParser.CurrentToken.Text, out AnyOf<string, Expression, Type> value);
		bool flag2 = true;
		if (_parsingConfig.PrioritizePropertyOrFieldOverTheType && value.IsThird)
		{
			bool num = _it != null && FindPropertyOrField(_it.Type, _textParser.CurrentToken.Text, staticAccess: false) != null;
			bool flag3 = _symbols.ContainsKey(_textParser.CurrentToken.Text);
			if (num | flag3)
			{
				flag2 = false;
			}
		}
		if (flag & flag2)
		{
			if (_usedForOrderBy && (!_usedForOrderBy || (!_keywordsHelper.IsItOrRootOrParent(value) && _parsingConfig.RestrictOrderByToPropertyOrField)))
			{
				throw ParseError("No property or field '{0}' exists in type '{1}'", _textParser.CurrentToken.Text, TypeHelper.GetTypeName(_it?.Type));
			}
			switch (value.CurrentType)
			{
			case AnyOfType.First:
				switch (value.First)
				{
				case "it":
				case "$":
					return ParseIt();
				case "^":
				case "parent":
					return ParseParent();
				case "~":
				case "root":
					return ParseRoot();
				case "iif":
					return ParseFunctionIIF();
				case "isnull":
					return ParseFunctionIsNull();
				case "new":
					if (_parsingConfig.DisallowNewKeyword)
					{
						throw ParseError("Using the new operator is not allowed via the ParsingConfig.");
					}
					return ParseNew();
				case "np":
					return ParseFunctionNullPropagation();
				case "is":
					return ParseFunctionIs();
				case "as":
					return ParseFunctionAs();
				case "cast":
					return ParseFunctionCast();
				}
				break;
			case AnyOfType.Second:
				_textParser.NextToken();
				return value.Second;
			case AnyOfType.Third:
				return ParseTypeAccess(value.Third, getNext: true);
			}
		}
		if (_symbols.TryGetValue(_textParser.CurrentToken.Text, out object value2) || (_externals != null && _externals.TryGetValue(_textParser.CurrentToken.Text, out value2)) || _internals.TryGetValue(_textParser.CurrentToken.Text, out value2))
		{
			Expression expression = value2 as Expression;
			if (expression == null)
			{
				expression = Expression.Constant(value2);
			}
			else if (expression is LambdaExpression lambda)
			{
				return ParseLambdaInvocation(lambda);
			}
			_textParser.NextToken();
			return expression;
		}
		if (_it != null)
		{
			return ParseMemberAccess(null, _it);
		}
		throw ParseError("Unknown identifier '{0}'", _textParser.CurrentToken.Text);
	}

	private Expression ParseIt()
	{
		if (_it == null)
		{
			throw ParseError("No 'it' is in scope");
		}
		_textParser.NextToken();
		return _it;
	}

	private Expression ParseParent()
	{
		if (_parent == null)
		{
			throw ParseError("No 'parent' is in scope");
		}
		_textParser.NextToken();
		return _parent;
	}

	private Expression ParseRoot()
	{
		if (_root == null)
		{
			throw ParseError("No 'root' is in scope");
		}
		_textParser.NextToken();
		return _root;
	}

	private Expression ParseFunctionIsNull()
	{
		int pos = _textParser.CurrentToken.Pos;
		_textParser.NextToken();
		Expression[] array = ParseArgumentList();
		if (array.Length != 2)
		{
			throw ParseError(pos, "The 'isnull' function requires two arguments");
		}
		return Expression.Coalesce(array[0], array[1]);
	}

	private Expression ParseFunctionIIF()
	{
		int pos = _textParser.CurrentToken.Pos;
		_textParser.NextToken();
		Expression[] array = ParseArgumentList();
		if (array.Length != 3)
		{
			throw ParseError(pos, "The 'iif' function requires three arguments");
		}
		return GenerateConditional(array[0], array[1], array[2], nullPropagating: false, pos);
	}

	private Expression ParseFunctionNullPropagation()
	{
		int pos = _textParser.CurrentToken.Pos;
		_textParser.NextToken();
		Expression[] array = ParseArgumentList();
		if (array.Length != 1 && array.Length != 2)
		{
			throw ParseError(pos, "The 'np' (null-propagation) function requires 1 or 2 arguments");
		}
		if (_expressionHelper.ExpressionQualifiesForNullPropagation(array[0]))
		{
			Expression expressionIfFalse = ((array.Length == 2) ? array[1] : Expression.Constant(null));
			if (_expressionHelper.TryGenerateAndAlsoNotNullExpression(array[0], addSelf: true, out Expression generatedExpression))
			{
				return GenerateConditional(generatedExpression, array[0], expressionIfFalse, nullPropagating: true, pos);
			}
			return array[0];
		}
		throw ParseError(pos, "The 'np' (null-propagation) function requires the first argument to be a MemberExpression, ParameterExpression or MethodCallExpression");
	}

	private Expression ParseFunctionIs()
	{
		int pos = _textParser.CurrentToken.Pos;
		string text = _textParser.CurrentToken.Text;
		_textParser.NextToken();
		Expression[] array = ParseArgumentList();
		if (array.Length != 1 && array.Length != 2)
		{
			throw ParseError(pos, "The '{0}' function requires 1 or 2 arguments", text);
		}
		Expression argumentExpression;
		Expression expression;
		if (array.Length == 1)
		{
			argumentExpression = array[0];
			expression = _it;
		}
		else
		{
			argumentExpression = array[1];
			expression = array[0];
		}
		return Expression.TypeIs(expression, ResolveTypeFromArgumentExpression(text, argumentExpression, array.Length));
	}

	private Expression ParseFunctionAs()
	{
		int pos = _textParser.CurrentToken.Pos;
		string text = _textParser.CurrentToken.Text;
		_textParser.NextToken();
		Expression[] array = ParseArgumentList();
		if (array.Length != 1 && array.Length != 2)
		{
			throw ParseError(pos, "The '{0}' function requires 1 or 2 arguments", text);
		}
		Expression argumentExpression;
		Expression expression;
		if (array.Length == 1)
		{
			argumentExpression = array[0];
			expression = _it;
		}
		else
		{
			argumentExpression = array[1];
			expression = array[0];
		}
		return Expression.TypeAs(expression, ResolveTypeFromArgumentExpression(text, argumentExpression, array.Length));
	}

	private Expression ParseFunctionCast()
	{
		int pos = _textParser.CurrentToken.Pos;
		string text = _textParser.CurrentToken.Text;
		_textParser.NextToken();
		Expression[] array = ParseArgumentList();
		if (array.Length != 1 && array.Length != 2)
		{
			throw ParseError(pos, "The '{0}' function requires 1 or 2 arguments", text);
		}
		Expression argumentExpression;
		Expression expression;
		if (array.Length == 1)
		{
			argumentExpression = array[0];
			expression = _it;
		}
		else
		{
			argumentExpression = array[1];
			expression = array[0];
		}
		Type type = ResolveTypeFromArgumentExpression(text, argumentExpression, array.Length);
		if (TryGenerateConversion(expression, type, out Expression expression2))
		{
			return expression2;
		}
		return Expression.ConvertChecked(expression, type);
	}

	private Expression GenerateConditional(Expression test, Expression expressionIfTrue, Expression expressionIfFalse, bool nullPropagating, int errorPos)
	{
		if (test.Type != typeof(bool))
		{
			throw ParseError(errorPos, "The first expression must be of type 'Boolean'");
		}
		if (expressionIfTrue.Type != expressionIfFalse.Type)
		{
			if (Constants.IsNull(expressionIfTrue) && expressionIfFalse.Type.GetTypeInfo().IsValueType)
			{
				if (nullPropagating && _parsingConfig.NullPropagatingUseDefaultValueForNonNullableValueTypes)
				{
					expressionIfTrue = (TypeHelper.IsNullableType(expressionIfFalse.Type) ? Expression.Constant(null, expressionIfFalse.Type) : _expressionHelper.GenerateDefaultExpression(expressionIfFalse.Type));
				}
				else
				{
					Type type = TypeHelper.ToNullableType(expressionIfFalse.Type);
					expressionIfTrue = Expression.Constant(null, type);
					if (!TypeHelper.IsNullableType(expressionIfFalse.Type))
					{
						expressionIfFalse = Expression.Convert(expressionIfFalse, type);
					}
				}
				return Expression.Condition(test, expressionIfTrue, expressionIfFalse);
			}
			if (Constants.IsNull(expressionIfFalse) && expressionIfTrue.Type.GetTypeInfo().IsValueType)
			{
				if (nullPropagating && _parsingConfig.NullPropagatingUseDefaultValueForNonNullableValueTypes)
				{
					expressionIfFalse = (TypeHelper.IsNullableType(expressionIfTrue.Type) ? Expression.Constant(null, expressionIfTrue.Type) : _expressionHelper.GenerateDefaultExpression(expressionIfTrue.Type));
				}
				else
				{
					Type type2 = TypeHelper.ToNullableType(expressionIfTrue.Type);
					expressionIfFalse = Expression.Constant(null, type2);
					if (!TypeHelper.IsNullableType(expressionIfTrue.Type))
					{
						expressionIfTrue = Expression.Convert(expressionIfTrue, type2);
					}
				}
				return Expression.Condition(test, expressionIfTrue, expressionIfFalse);
			}
			Expression expression = ((!Constants.IsNull(expressionIfFalse)) ? _parsingConfig.ExpressionPromoter.Promote(expressionIfTrue, expressionIfFalse.Type, exact: true, convertExpression: false) : null);
			Expression expression2 = ((!Constants.IsNull(expressionIfTrue)) ? _parsingConfig.ExpressionPromoter.Promote(expressionIfFalse, expressionIfTrue.Type, exact: true, convertExpression: false) : null);
			if (expression != null && expression2 == null)
			{
				expressionIfTrue = expression;
			}
			else
			{
				if (expression2 == null || expression != null)
				{
					string text = ((!Constants.IsNull(expressionIfTrue)) ? expressionIfTrue.Type.Name : "null");
					string text2 = ((!Constants.IsNull(expressionIfFalse)) ? expressionIfFalse.Type.Name : "null");
					if (expression != null)
					{
						throw ParseError(errorPos, "Both of the types '{0}' and '{1}' convert to the other", text, text2);
					}
					throw ParseError(errorPos, "Neither of the types '{0}' and '{1}' converts to the other", text, text2);
				}
				expressionIfFalse = expression2;
			}
		}
		return Expression.Condition(test, expressionIfTrue, expressionIfFalse);
	}

	private Expression ParseNew()
	{
		_textParser.NextToken();
		if (_textParser.CurrentToken.Id != TokenId.OpenParen && _textParser.CurrentToken.Id != TokenId.OpenCurlyParen && _textParser.CurrentToken.Id != TokenId.OpenBracket && _textParser.CurrentToken.Id != TokenId.Identifier)
		{
			throw ParseError("'(' or Identifier expected");
		}
		Type type = null;
		if (_textParser.CurrentToken.Id == TokenId.Identifier)
		{
			string text = _textParser.CurrentToken.Text;
			_textParser.NextToken();
			while (true)
			{
				TokenId id = _textParser.CurrentToken.Id;
				if ((id != TokenId.Plus && id != TokenId.Dot) || 1 == 0)
				{
					break;
				}
				string text2 = _textParser.CurrentToken.Text;
				_textParser.NextToken();
				if (_textParser.CurrentToken.Id != TokenId.Identifier)
				{
					throw ParseError("Identifier expected");
				}
				text = text + text2 + _textParser.CurrentToken.Text;
				_textParser.NextToken();
			}
			if (!_typeFinder.TryFindTypeByName(text, new ParameterExpression[3] { _it, _parent, _root }, forceUseCustomTypeProvider: false, out type))
			{
				throw ParseError(_textParser.CurrentToken.Pos, "Type '{0}' not found", text);
			}
			if (_textParser.CurrentToken.Id != TokenId.OpenParen && _textParser.CurrentToken.Id != TokenId.OpenBracket && _textParser.CurrentToken.Id != TokenId.OpenCurlyParen)
			{
				throw ParseError("'(' expected");
			}
		}
		bool flag = false;
		if (_textParser.CurrentToken.Id == TokenId.OpenBracket)
		{
			_textParser.NextToken();
			_textParser.ValidateToken(TokenId.CloseBracket, "']' expected");
			_textParser.NextToken();
			_textParser.ValidateToken(TokenId.OpenCurlyParen, "'{' expected");
			flag = true;
		}
		_textParser.NextToken();
		List<DynamicProperty> list = new List<DynamicProperty>();
		List<Expression> list2 = new List<Expression>();
		while (_textParser.CurrentToken.Id != TokenId.CloseParen && _textParser.CurrentToken.Id != TokenId.CloseCurlyParen)
		{
			int pos = _textParser.CurrentToken.Pos;
			Expression expression = ParseConditionalOperator();
			string memberName;
			if (!flag)
			{
				if (TokenIsIdentifier("as"))
				{
					_textParser.NextToken();
					memberName = GetIdentifierAs();
				}
				else if (!TryGetMemberName(expression, out memberName))
				{
					if (expression is MethodCallExpression methodCallExpression && methodCallExpression.Arguments.Count == 1)
					{
						Expression expression2 = methodCallExpression.Arguments[0];
						ConstantExpression methodCallExpressionArgument = expression2 as ConstantExpression;
						if (methodCallExpressionArgument != null && methodCallExpressionArgument.Type == typeof(string) && list.All((DynamicProperty x) => x.Name != (string)methodCallExpressionArgument.Value))
						{
							memberName = (string)methodCallExpressionArgument.Value;
							goto IL_033f;
						}
					}
					throw ParseError(pos, "Expression is missing an 'as' clause");
				}
				goto IL_033f;
			}
			goto IL_035c;
			IL_033f:
			if (!string.IsNullOrEmpty(memberName))
			{
				list.Add(new DynamicProperty(memberName, expression.Type));
			}
			goto IL_035c;
			IL_035c:
			list2.Add(expression);
			if (_textParser.CurrentToken.Id != TokenId.Comma)
			{
				break;
			}
			_textParser.NextToken();
		}
		if (_textParser.CurrentToken.Id != TokenId.CloseParen && _textParser.CurrentToken.Id != TokenId.CloseCurlyParen)
		{
			throw ParseError("')' or ',' expected");
		}
		_textParser.NextToken();
		if (flag)
		{
			return CreateArrayInitializerExpression(list2, type);
		}
		return CreateNewExpression(list, list2, type);
	}

	private Expression CreateArrayInitializerExpression(List<Expression> expressions, Type? newType)
	{
		if (expressions.Count == 0)
		{
			return Expression.NewArrayInit(newType ?? typeof(object));
		}
		if (newType != null)
		{
			IEnumerable<Expression> initializers = expressions.Select((Expression expression) => _parsingConfig.ExpressionPromoter.Promote(expression, newType, exact: true, convertExpression: true)).OfType<Expression>();
			return Expression.NewArrayInit(newType, initializers);
		}
		return Expression.NewArrayInit(expressions.All((Expression expression) => expression.Type == expressions[0].Type) ? expressions[0].Type : typeof(object), expressions);
	}

	private Expression CreateNewExpression(List<DynamicProperty> properties, List<Expression> expressions, Type? newType)
	{
		Type type = newType ?? _resultType;
		if (type == null)
		{
			type = DynamicClassFactory.CreateType(properties, _createParameterCtor);
		}
		PropertyInfo[] array = type.GetProperties();
		if (type.GetTypeInfo().BaseType == typeof(DynamicClass))
		{
			array = array.Where((PropertyInfo x) => x.Name != "Item").ToArray();
		}
		Type[] array2 = array.Select((PropertyInfo p) => p.PropertyType).ToArray();
		ConstructorInfo constructor = type.GetConstructor(array2);
		if (constructor != null)
		{
			ParameterInfo[] constructorParameters = constructor.GetParameters();
			if (constructorParameters.Length == expressions.Count)
			{
				bool flag = !properties.All((DynamicProperty p) => constructorParameters.Any((ParameterInfo cp) => cp.Name == p.Name && (cp.ParameterType == p.Type || p.Type == Nullable.GetUnderlyingType(cp.ParameterType))));
				List<Expression> list = new List<Expression>();
				for (int num = 0; num < constructorParameters.Length; num++)
				{
					if (flag)
					{
						list.AddIfNotNull(_parsingConfig.ExpressionPromoter.Promote(expressions[num], array2[num], exact: true, convertExpression: true));
						continue;
					}
					Type propertyType = constructorParameters[num].ParameterType;
					string cParameterName = constructorParameters[num].Name;
					var anon = properties.Select((DynamicProperty p, int index) => new { p, index }).First(p => p.p.Name == cParameterName && (p.p.Type == propertyType || p.p.Type == Nullable.GetUnderlyingType(propertyType)));
					list.AddIfNotNull(_parsingConfig.ExpressionPromoter.Promote(expressions[anon.index], propertyType, exact: true, convertExpression: true));
				}
				return Expression.New(constructor, (IEnumerable<Expression>)list, (IEnumerable<MemberInfo>)array);
			}
		}
		Type[] types = properties.Select((DynamicProperty p) => p.Type).ToArray();
		ConstructorInfo constructor2 = type.GetConstructor(types);
		if (constructor2 != null)
		{
			Expression[] arguments = constructor2.GetParameters().Select((ParameterInfo t, int i) => _parsingConfig.ExpressionPromoter.Promote(expressions[i], t.ParameterType, exact: true, convertExpression: true)).OfType<Expression>()
				.ToArray();
			return Expression.New(constructor2, arguments);
		}
		MemberBinding[] array3 = new MemberBinding[properties.Count];
		for (int num2 = 0; num2 < array3.Length; num2++)
		{
			string name = properties[num2].Name;
			PropertyInfo property = type.GetProperty(name);
			MemberInfo member;
			Type type2;
			if (property != null)
			{
				member = property;
				type2 = property.PropertyType;
			}
			else
			{
				FieldInfo field = type.GetField(name);
				if (field == null)
				{
					throw ParseError("No property or field '{0}' exists in type '{1}'", name, TypeHelper.GetTypeName(type));
				}
				member = field;
				type2 = field.FieldType;
			}
			Expression expression = _parsingConfig.ExpressionPromoter.Promote(expressions[num2], type2, exact: true, convertExpression: true) ?? Expression.Convert(expressions[num2], type2);
			array3[num2] = Expression.Bind(member, expression);
		}
		return Expression.MemberInit(Expression.New(type), array3);
	}

	private Expression ParseLambdaInvocation(LambdaExpression lambda)
	{
		int pos = _textParser.CurrentToken.Pos;
		_textParser.NextToken();
		Expression[] args = ParseArgumentList();
		Expression instance = null;
		if (_methodFinder.FindMethod(lambda.Type, "Invoke", staticAccess: false, ref instance, ref args, out MethodBase _) != 1)
		{
			throw ParseError(pos, "Argument list incompatible with lambda expression");
		}
		return Expression.Invoke(lambda, args);
	}

	private Expression ParseTypeAccess(Type type, bool getNext)
	{
		int pos = _textParser.CurrentToken.Pos;
		if (getNext)
		{
			_textParser.NextToken();
		}
		if (_textParser.CurrentToken.Id == TokenId.Question)
		{
			if (!type.GetTypeInfo().IsValueType || TypeHelper.IsNullableType(type))
			{
				throw ParseError(pos, "Type '{0}' has no nullable form", TypeHelper.GetTypeName(type));
			}
			type = typeof(Nullable<>).MakeGenericType(type);
			_textParser.NextToken();
		}
		bool flag = _textParser.CurrentToken.Id == TokenId.StringLiteral;
		if ((_textParser.CurrentToken.Id == TokenId.OpenParen) | flag)
		{
			Expression[] args;
			if (flag)
			{
				AnyOf<Expression, Type> anyOf = ParseStringLiteral(forceParseAsString: true);
				args = new Expression[1] { anyOf.First };
			}
			else
			{
				args = ParseArgumentList();
			}
			if (args.Length == 1 && (args[0] == null || args[0] is ConstantExpression) && TryGenerateConversion(args[0], type, out Expression expression))
			{
				return expression;
			}
			if (args.Length == 1)
			{
				Type type2 = args[0].Type;
				if (type.GetTypeInfo().IsValueType && TypeHelper.IsNullableType(type) && type2.GetTypeInfo().IsValueType)
				{
					return Expression.Convert(args[0], type);
				}
			}
			ConstructorInfo[] methods = (from c in type.GetConstructors()
				where !c.GetParameters().Any((ParameterInfo p) => p.ParameterType.GetTypeInfo().IsPointer)
				select c).ToArray();
			MethodBase method;
			switch (_methodFinder.FindBestMethodBasedOnArguments(methods, ref args, out method))
			{
			case 0:
				if (args.Length == 1 && TryGenerateConversion(args[0], type, out expression))
				{
					return expression;
				}
				throw ParseError(pos, "No matching constructor in type '{0}'", TypeHelper.GetTypeName(type));
			case 1:
				return Expression.New((ConstructorInfo)method, args);
			default:
				throw ParseError(pos, "Ambiguous invocation of '{0}' constructor", TypeHelper.GetTypeName(type));
			}
		}
		_textParser.ValidateToken(TokenId.Dot, "'.' or '(' or string literal expected");
		_textParser.NextToken();
		return ParseMemberAccess(type, null);
	}

	private bool TryGenerateConversion(Expression sourceExpression, Type destinationType, [_003Ccbb5345e_002Dab4e_002D44de_002Db9ce_002D35d4e4c2be92_003ENotNullWhen(true)] out Expression? expression)
	{
		Type type = sourceExpression.Type;
		if (type == destinationType)
		{
			expression = sourceExpression;
			return true;
		}
		if (type.GetTypeInfo().IsValueType && destinationType.GetTypeInfo().IsValueType)
		{
			if ((TypeHelper.IsNullableType(type) || TypeHelper.IsNullableType(destinationType)) && TypeHelper.GetNonNullableType(type) == TypeHelper.GetNonNullableType(destinationType))
			{
				expression = Expression.Convert(sourceExpression, destinationType);
				return true;
			}
			if (((TypeHelper.IsNumericType(type) || TypeHelper.IsEnumType(type)) && TypeHelper.IsNumericType(destinationType)) || TypeHelper.IsEnumType(destinationType))
			{
				expression = Expression.ConvertChecked(sourceExpression, destinationType);
				return true;
			}
		}
		if (type.IsAssignableFrom(destinationType) || destinationType.IsAssignableFrom(type) || type.GetTypeInfo().IsInterface || destinationType.GetTypeInfo().IsInterface)
		{
			expression = Expression.Convert(sourceExpression, destinationType);
			return true;
		}
		if (sourceExpression is ConstantExpression { Value: string value })
		{
			TypeConverter converter = _typeConverterFactory.GetConverter(destinationType);
			if (converter.CanConvertFrom(typeof(string)))
			{
				object value2 = converter.ConvertFromInvariantString(value);
				expression = Expression.Constant(value2, destinationType);
				return true;
			}
		}
		if (type.GetTypeInfo().GetDeclaredMethods("op_Explicit").Any((MethodInfo m) => m.ReturnType == destinationType))
		{
			expression = Expression.Convert(sourceExpression, destinationType);
			return true;
		}
		MethodInfo method = destinationType.GetMethod("Parse", new Type[1] { sourceExpression.Type });
		if (method != null)
		{
			expression = Expression.Call(method, sourceExpression);
			return true;
		}
		expression = null;
		return false;
	}

	private Expression ParseMemberAccess(Type? type, Expression? expression, string? id = null)
	{
		int pos = _textParser.CurrentToken.Pos;
		if (expression != null && (object)type == null)
		{
			type = expression.Type;
		}
		if (id == null)
		{
			id = GetIdentifier();
			_textParser.NextToken();
		}
		if (_textParser.CurrentToken.Id == TokenId.Lambda && _it?.Type == type)
		{
			return ParseAsLambda(id);
		}
		if (_textParser.CurrentToken.Id == TokenId.OpenParen)
		{
			Expression[] args = null;
			bool flag = expression == null;
			bool flag2 = expression is ConstantExpression constantExpression && constantExpression.Value is string;
			bool flag3 = type == typeof(string) && _methodFinder.ContainsMethod(type, id, flag);
			if (!flag && !flag2 && !flag3 && TypeHelper.TryFindGenericType(typeof(IEnumerable<>), type, out Type foundType) && TryParseEnumerable(expression, foundType, id, type, out args, out Expression expression2))
			{
				return expression2;
			}
			if (args == null)
			{
				args = ParseArgumentList();
			}
			MethodBase method;
			switch (_methodFinder.FindMethod(type, id, flag, ref expression, ref args, out method))
			{
			case 0:
				throw ParseError(pos, "No applicable method '{0}' exists in type '{1}'", id, TypeHelper.GetTypeName(type));
			case 1:
			{
				MethodInfo methodInfo = (MethodInfo)method;
				if (!PredefinedTypesHelper.IsPredefinedType(_parsingConfig, methodInfo.DeclaringType) && !PredefinedMethodsHelper.IsPredefinedMethod(_parsingConfig, methodInfo))
				{
					throw ParseError(pos, "Method '{0}' on type '{1}' is not accessible.", id, TypeHelper.GetTypeName(methodInfo.DeclaringType));
				}
				MethodInfo methodToCall;
				if (!methodInfo.IsGenericMethod)
				{
					methodToCall = methodInfo;
				}
				else
				{
					IEnumerable<Type> source = from a in methodInfo.GetParameters()
						where a.ParameterType.IsGenericParameter
						select args[a.Position].Type;
					methodToCall = methodInfo.MakeGenericMethod(source.ToArray());
				}
				return CallMethod(expression, methodToCall, args);
			}
			default:
				throw ParseError(pos, "Ambiguous invocation of method '{0}' in type '{1}'", id, TypeHelper.GetTypeName(type));
			}
		}
		if (TypeHelper.TryParseEnum(id, type, out object enumValue))
		{
			return Expression.Constant(enumValue);
		}
		if (TryFindPropertyOrField(type, id, expression, out Expression propertyOrFieldExpression))
		{
			return propertyOrFieldExpression;
		}
		bool flag4 = !_parsingConfig.PrioritizePropertyOrFieldOverTheType || (_parsingConfig.PrioritizePropertyOrFieldOverTheType && expression != null);
		if (!_parsingConfig.DisableMemberAccessToIndexAccessorFallback & flag4)
		{
			MethodInfo methodInfo2 = expression?.Type.GetMethod("get_Item", new Type[1] { typeof(string) });
			if (methodInfo2 != null)
			{
				return Expression.Call(expression, methodInfo2, Expression.Constant(id));
			}
		}
		if (type == typeof(object))
		{
			return _expressionHelper.ConvertToExpandoObjectAndCreateDynamicExpression(expression, type, id);
		}
		TokenId id2 = _textParser.CurrentToken.Id;
		if ((id2 == TokenId.Plus || id2 == TokenId.Dot) ? true : false)
		{
			return ParseAsEnumOrNestedClass(id);
		}
		throw ParseError(pos, "No property or field '{0}' exists in type '{1}'", id, TypeHelper.GetTypeName(type));
	}

	private bool TryFindPropertyOrField(Type type, string id, Expression? expression, [_003Ccbb5345e_002Dab4e_002D44de_002Db9ce_002D35d4e4c2be92_003ENotNullWhen(true)] out Expression? propertyOrFieldExpression)
	{
		MemberInfo memberInfo = FindPropertyOrField(type, id, expression == null);
		if (!(memberInfo is PropertyInfo propertyInfo))
		{
			if (memberInfo is FieldInfo fieldInfo)
			{
				propertyOrFieldExpression = (fieldInfo.IsStatic ? Expression.Field(null, fieldInfo) : Expression.Field(expression, fieldInfo));
				return true;
			}
			propertyOrFieldExpression = null;
			return false;
		}
		bool flag = propertyInfo?.GetGetMethod().IsStatic ?? propertyInfo?.GetSetMethod().IsStatic ?? false;
		propertyOrFieldExpression = (flag ? Expression.Property(null, propertyInfo) : Expression.Property(expression, propertyInfo));
		return true;
	}

	private static Expression CallMethod(Expression? expression, MethodInfo methodToCall, Expression[] args)
	{
		if (!args.OfType<ParameterExpression>().Any((ParameterExpression p) => p.IsByRef))
		{
			return Expression.Call(expression, methodToCall, args);
		}
		List<Expression> list = new List<Expression>();
		List<ParameterExpression> list2 = new List<ParameterExpression>();
		foreach (Expression expression2 in args)
		{
			if (expression2 is ParameterExpression { IsByRef: not false } parameterExpression)
			{
				ParameterExpression item = Expression.Variable(parameterExpression.Type, parameterExpression.Name);
				list.Add(item);
				list2.Add(item);
			}
			else
			{
				list.Add(expression2);
			}
		}
		MethodCallExpression right = Expression.Call(expression, methodToCall, list);
		ParameterExpression parameterExpression2 = Expression.Variable(methodToCall.ReturnType);
		list2.Add(parameterExpression2);
		return Expression.Lambda(Expression.Block(list2.ToArray(), Expression.Assign(parameterExpression2, right), parameterExpression2), (ParameterExpression)expression);
	}

	private Expression ParseAsLambda(string id)
	{
		_internals.Add(id, _it);
		string itName = ItName;
		if (string.Equals(ItName, "it"))
		{
			ItName = id;
		}
		_textParser.NextToken();
		LastLambdaItName = ItName;
		Expression result = ParseConditionalOperator();
		_internals.Remove(id);
		ItName = itName;
		return result;
	}

	private Expression ParseAsEnumOrNestedClass(string id)
	{
		List<string> list = new List<string> { id };
		while (true)
		{
			TokenId id2 = _textParser.CurrentToken.Id;
			if ((id2 != TokenId.Plus && id2 != TokenId.Dot) || 1 == 0)
			{
				break;
			}
			id2 = _textParser.CurrentToken.Id;
			if ((id2 == TokenId.Plus || id2 == TokenId.Dot) ? true : false)
			{
				list.Add(_textParser.CurrentToken.Text);
				_textParser.NextToken();
			}
			if (_textParser.CurrentToken.Id == TokenId.Identifier)
			{
				list.Add(_textParser.CurrentToken.Text);
				_textParser.NextToken();
			}
		}
		string text = string.Concat(list.Take(list.Count - 2).ToArray());
		if (!_typeFinder.TryFindTypeByName(text, null, forceUseCustomTypeProvider: true, out Type type))
		{
			throw ParseError(_textParser.CurrentToken.Pos, "Type '{0}' not found", text);
		}
		bool flag = TypeHelper.IsEnumType(type);
		string text2 = list.LastOrDefault();
		if (text2 == null)
		{
			if (flag)
			{
				throw ParseError(_textParser.CurrentToken.Pos, "Enum type '{0}' not found", text);
			}
			throw ParseError(_textParser.CurrentToken.Pos, "Unknown identifier '{0}'", text);
		}
		if (flag)
		{
			if (TypeHelper.TryParseEnum(text2, type, out object enumValue))
			{
				return Expression.Constant(enumValue);
			}
			throw ParseError(_textParser.CurrentToken.Pos, "Enum value '{0}' is not defined in enum type '{1}'", text2, text);
		}
		return ParseMemberAccess(type, null, text2);
	}

	private bool TryParseEnumerable(Expression instance, Type enumerableType, string methodName, Type? type, out Expression[]? args, [_003Ccbb5345e_002Dab4e_002D44de_002Db9ce_002D35d4e4c2be92_003ENotNullWhen(true)] out Expression? expression)
	{
		Type type2 = enumerableType.GetTypeInfo().GetGenericTypeArguments()[0];
		ParameterExpression parent = _parent;
		_parent = _it;
		ParameterExpression it = _it;
		ParameterExpression parameterExpression = ParameterExpressionHelper.CreateParameterExpression(type2, string.Empty, _parsingConfig.RenameEmptyParameterExpressionNames);
		if (new string[4] { "Contains", "ContainsKey", "Skip", "Take" }.Contains(methodName))
		{
			_it = it;
		}
		else
		{
			_it = parameterExpression;
		}
		args = ParseArgumentList();
		Expression[] array = args.ToArray();
		_it = it;
		_parent = parent;
		Type type3 = type ?? instance.Type;
		if (type3 == typeof(string) && _methodFinder.ContainsMethod(type3, methodName, staticAccess: false, instance, ref args))
		{
			args = array;
			expression = null;
			return false;
		}
		if (type != null && TypeHelper.IsDictionary(type) && _methodFinder.ContainsMethod(type, methodName, staticAccess: false))
		{
			MethodInfo method = type.GetMethod(methodName);
			expression = Expression.Call(instance, method, args);
			return true;
		}
		bool flag = _methodFinder.CheckAggregateMethodAndTryUpdateArgsToMatchMethodArgs(methodName, ref args);
		Type typeFromHandle = typeof(Enumerable);
		if (TypeHelper.TryFindGenericType(typeof(IQueryable<>), type, out Type _) && _methodFinder.ContainsMethod(typeof(Queryable), methodName))
		{
			typeFromHandle = typeof(Queryable);
		}
		if (flag && args.Length == 0 && _methodFinder.TryFindAggregateMethod(typeFromHandle, methodName, type3, out MethodInfo aggregateMethod))
		{
			expression = Expression.Call(null, aggregateMethod, instance);
			return true;
		}
		Type[] typeArguments;
		if (new string[2] { "OfType", "Cast" }.Contains(methodName))
		{
			if (args.Length != 1)
			{
				throw ParseError(_textParser.CurrentToken.Pos, "The '{0}' function requires one argument", methodName);
			}
			typeArguments = new Type[1] { ResolveTypeFromArgumentExpression(methodName, args[0]) };
			args = Array.Empty<Expression>();
		}
		else if (new string[8] { "Max", "Min", "Select", "OrderBy", "OrderByDescending", "ThenBy", "ThenByDescending", "GroupBy" }.Contains(methodName))
		{
			if (args.Length == 2)
			{
				typeArguments = new Type[3]
				{
					type2,
					args[0].Type,
					args[1].Type
				};
			}
			else
			{
				typeArguments = ((args.Length != 1) ? new Type[1] { type2 } : new Type[2]
				{
					type2,
					args[0].Type
				});
			}
		}
		else if (methodName == "SelectMany")
		{
			Type type4 = Expression.Lambda(args[0], parameterExpression).Body.Type;
			Type type5 = type4.GetInterfaces().Union(new _003C_003Ez__ReadOnlySingleElementList<Type>(type4)).Single((Type i) => i.Name == typeof(IEnumerable<>).Name)
				.GetTypeInfo()
				.GetGenericTypeArguments()[0];
			typeArguments = new Type[2] { type2, type5 };
		}
		else
		{
			typeArguments = new Type[1] { type2 };
		}
		if (args.Length == 0)
		{
			args = new Expression[1] { instance };
		}
		else if (new string[10] { "Concat", "Contains", "ContainsKey", "DefaultIfEmpty", "Except", "Intersect", "Skip", "Take", "Union", "SequenceEqual" }.Contains(methodName))
		{
			args = new Expression[2]
			{
				instance,
				args[0]
			};
		}
		else if (args.Length == 2)
		{
			args = new Expression[3]
			{
				instance,
				Expression.Lambda(args[0], parameterExpression),
				Expression.Lambda(args[1], parameterExpression)
			};
		}
		else
		{
			args = new Expression[2]
			{
				instance,
				Expression.Lambda(args[0], parameterExpression)
			};
		}
		expression = Expression.Call(typeFromHandle, methodName, typeArguments, args);
		return true;
	}

	private Type ResolveTypeFromArgumentExpression(string functionName, Expression argumentExpression, int? arguments = null)
	{
		string text;
		if (arguments.HasValue)
		{
			text = ((arguments == 1) ? "first " : "second ");
		}
		else
		{
			text = string.Empty;
		}
		if (!(argumentExpression is ConstantExpression constantExpression))
		{
			if (argumentExpression is MemberExpression expression && _expressionHelper.TryUnwrapAsConstantExpression(expression, out ConstantExpression value))
			{
				return ResolveTypeFromExpressionValue(functionName, value, text);
			}
			throw ParseError(_textParser.CurrentToken.Pos, "The '{0}' function requires the {1}argument to be not null and of type {2}.", functionName, text, "ConstantExpression");
		}
		return ResolveTypeFromExpressionValue(functionName, constantExpression, text);
	}

	private Type ResolveTypeFromExpressionValue(string functionName, ConstantExpression constantExpression, string argument)
	{
		object value = constantExpression.Value;
		if (!(value is string typeName))
		{
			if (value is Type result)
			{
				return result;
			}
			throw ParseError(_textParser.CurrentToken.Pos, "The '{0}' function requires the {1}argument to be not null and of type {2}.", functionName, argument, "string or System.Type");
		}
		return ResolveTypeStringFromArgument(typeName);
	}

	private Type ResolveTypeStringFromArgument(string typeName)
	{
		bool flag = false;
		if (typeName.EndsWith("?"))
		{
			typeName = typeName.TrimEnd('?');
			flag = true;
		}
		if (!_typeFinder.TryFindTypeByName(typeName, new ParameterExpression[3] { _it, _parent, _root }, forceUseCustomTypeProvider: true, out Type type))
		{
			throw ParseError(_textParser.CurrentToken.Pos, "Type '{0}' not found", typeName);
		}
		if (!flag)
		{
			return type;
		}
		return TypeHelper.ToNullableType(type);
	}

	private Expression[] ParseArgumentList()
	{
		_textParser.ValidateToken(TokenId.OpenParen, "'(' expected");
		_textParser.NextToken();
		Expression[] result = ((_textParser.CurrentToken.Id != TokenId.CloseParen) ? ParseArguments() : Array.Empty<Expression>());
		_textParser.ValidateToken(TokenId.CloseParen, "')' or ',' expected");
		_textParser.NextToken();
		return result;
	}

	private Expression[] ParseArguments()
	{
		List<Expression> list = new List<Expression>();
		while (true)
		{
			Expression argument = ParseOutKeyword();
			_expressionHelper.WrapConstantExpression(ref argument);
			list.Add(argument);
			if (_textParser.CurrentToken.Id != TokenId.Comma)
			{
				break;
			}
			_textParser.NextToken();
		}
		return list.ToArray();
	}

	private Expression ParseElementAccess(Expression expr)
	{
		int pos = _textParser.CurrentToken.Pos;
		_textParser.ValidateToken(TokenId.OpenBracket, "'(' expected");
		_textParser.NextToken();
		Expression[] array = ParseArguments();
		_textParser.ValidateToken(TokenId.CloseBracket, "']' or ',' expected");
		_textParser.NextToken();
		if (expr.Type.IsArray)
		{
			if (expr.Type.GetArrayRank() != 1 || array.Length != 1)
			{
				throw ParseError(pos, "Indexing of multi-dimensional arrays is not supported");
			}
			Expression expression = _parsingConfig.ExpressionPromoter.Promote(array[0], typeof(int), exact: true, convertExpression: false);
			if (expression == null)
			{
				throw ParseError(pos, "Array index must be an integer expression");
			}
			return Expression.ArrayIndex(expr, expression);
		}
		MethodBase method;
		switch (_methodFinder.FindIndexer(expr.Type, array, out method))
		{
		case 0:
			throw ParseError(pos, "No applicable indexer exists in type '{0}'", TypeHelper.GetTypeName(expr.Type));
		case 1:
		{
			MethodInfo methodInfo = (MethodInfo)method;
			Type parameterType = methodInfo.GetParameters().First().ParameterType;
			Expression expression2 = array[0];
			if (parameterType != expression2.Type)
			{
				expression2 = Expression.Convert(expression2, parameterType);
			}
			return Expression.Call(expr, methodInfo, expression2);
		}
		default:
			throw ParseError(pos, "Ambiguous invocation of indexer in type '{0}'", TypeHelper.GetTypeName(expr.Type));
		}
	}

	internal static Type ToNullableType(Type type)
	{
		Check.NotNull(type, "type");
		if (!type.GetTypeInfo().IsValueType || TypeHelper.IsNullableType(type))
		{
			throw ParseError(-1, "Type '{0}' has no nullable form", TypeHelper.GetTypeName(type));
		}
		return typeof(Nullable<>).MakeGenericType(type);
	}

	private static bool TryGetMemberName(Expression expression, out string? memberName)
	{
		MemberExpression memberExpression = expression as MemberExpression;
		if (memberExpression == null && expression.NodeType == ExpressionType.Coalesce)
		{
			memberExpression = (expression as BinaryExpression)?.Left as MemberExpression;
		}
		if (memberExpression != null)
		{
			memberName = memberExpression.Member.Name;
			return true;
		}
		memberName = null;
		return false;
	}

	private void CheckAndPromoteOperand(Type signatures, string opName, ref Expression expr, int errorPos)
	{
		Expression[] args = new Expression[1] { expr };
		if (!_methodFinder.ContainsMethod(signatures, "F", staticAccess: false, null, ref args))
		{
			throw IncompatibleOperandError(opName, expr, errorPos);
		}
		expr = args[0];
	}

	private bool TryGetOverloadedEqualityOperator(TokenId tokenId, ref Expression left, ref Expression right, ref Expression[] args)
	{
		if ((tokenId == TokenId.Equal || tokenId == TokenId.DoubleEqual) ? true : false)
		{
			if (!_methodFinder.ContainsMethod(left.Type, "op_Equality", staticAccess: true, null, ref args))
			{
				return _methodFinder.ContainsMethod(right.Type, "op_Equality", staticAccess: true, null, ref args);
			}
			return true;
		}
		if ((tokenId == TokenId.ExclamationEqual || tokenId == TokenId.LessGreater) ? true : false)
		{
			if (!_methodFinder.ContainsMethod(left.Type, "op_Inequality", staticAccess: true, null, ref args))
			{
				return _methodFinder.ContainsMethod(right.Type, "op_Inequality", staticAccess: true, null, ref args);
			}
			return true;
		}
		return false;
	}

	private bool TryGetOverloadedImplicitOperator(TokenId tokenId, ref Expression left, ref Expression right)
	{
		bool flag;
		switch (tokenId)
		{
		case TokenId.Ampersand:
		case TokenId.Bar:
		case TokenId.DoubleAmpersand:
		case TokenId.DoubleBar:
			flag = true;
			break;
		default:
			flag = false;
			break;
		}
		if (!flag)
		{
			return false;
		}
		Expression instance = null;
		bool result = false;
		if (left.Type != typeof(bool))
		{
			Expression[] args = new Expression[1] { left };
			if (_methodFinder.FindMethod(left.Type, "op_Implicit", staticAccess: true, ref instance, ref args, out MethodBase method) > 0 && method is MethodInfo methodInfo && methodInfo.ReturnType == typeof(bool))
			{
				left = Expression.Call(methodInfo, left);
				result = true;
			}
		}
		if (right.Type != typeof(bool))
		{
			Expression[] args2 = new Expression[1] { right };
			if (_methodFinder.FindMethod(right.Type, "op_Implicit", staticAccess: true, ref instance, ref args2, out MethodBase method2) > 0 && method2 is MethodInfo methodInfo2 && methodInfo2.ReturnType == typeof(bool))
			{
				right = Expression.Call(methodInfo2, right);
				result = true;
			}
		}
		return result;
	}

	private void CheckAndPromoteOperands(Type signatures, TokenId opId, string opName, ref Expression left, ref Expression right, int errorPos)
	{
		Expression[] args = new Expression[2] { left, right };
		if (TryGetOverloadedEqualityOperator(opId, ref left, ref right, ref args) || _methodFinder.ContainsMethod(signatures, "F", staticAccess: false, null, ref args))
		{
			left = args[0];
			right = args[1];
		}
		else if (!TryGetOverloadedImplicitOperator(opId, ref left, ref right))
		{
			throw IncompatibleOperandsError(opName, left, right, errorPos);
		}
	}

	private static Exception IncompatibleOperandError(string opName, Expression expr, int errorPos)
	{
		return ParseError(errorPos, "Operator '{0}' incompatible with operand type '{1}'", opName, TypeHelper.GetTypeName(expr.Type));
	}

	private static Exception IncompatibleOperandsError(string opName, Expression left, Expression right, int errorPos)
	{
		return ParseError(errorPos, "Operator '{0}' incompatible with operand types '{1}' and '{2}'", opName, TypeHelper.GetTypeName(left.Type), TypeHelper.GetTypeName(right.Type));
	}

	private MemberInfo? FindPropertyOrField(Type type, string memberName, bool staticAccess)
	{
		BindingFlags bindingFlags = ((_parsingConfig.PrioritizePropertyOrFieldOverTheType & staticAccess) ? BindingFlags.Static : (BindingFlags.Instance | BindingFlags.Static));
		BindingFlags bindingAttr = BindingFlags.DeclaredOnly | BindingFlags.Public | bindingFlags;
		foreach (Type selfAndBaseType in TypeHelper.GetSelfAndBaseTypes(type))
		{
			ParsingConfig parsingConfig = _parsingConfig;
			MemberFilter filter = ((parsingConfig != null && parsingConfig.IsCaseSensitive) ? Type.FilterName : Type.FilterNameIgnoreCase);
			MemberInfo[] array = selfAndBaseType.FindMembers(MemberTypes.Field | MemberTypes.Property, bindingAttr, filter, memberName);
			if (array.Length != 0)
			{
				return array[0];
			}
		}
		return null;
	}

	private bool TokenIsIdentifier(string id)
	{
		return _textParser.TokenIsIdentifier(id);
	}

	private string GetIdentifier()
	{
		_textParser.ValidateToken(TokenId.Identifier, "Identifier expected");
		return SanitizeId(_textParser.CurrentToken.Text);
	}

	private string GetIdentifierAs()
	{
		_textParser.ValidateToken(TokenId.Identifier, "Identifier expected");
		if (!_parsingConfig.SupportDotInPropertyNames)
		{
			string result = SanitizeId(_textParser.CurrentToken.Text);
			_textParser.NextToken();
			return result;
		}
		List<string> list = new List<string>();
		while (true)
		{
			TokenId id = _textParser.CurrentToken.Id;
			if ((id != TokenId.Identifier && id != TokenId.Dot) || 1 == 0)
			{
				break;
			}
			list.Add(_textParser.CurrentToken.Text);
			_textParser.NextToken();
		}
		return SanitizeId(string.Concat(list));
	}

	private static string SanitizeId(string id)
	{
		if (id.Length > 1 && id[0] == '@')
		{
			id = id.Substring(1);
		}
		return id;
	}

	private Exception ParseError(string format, params object[] args)
	{
		return ParseError(_textParser.CurrentToken.Pos, format, args);
	}

	private static Exception ParseError(int pos, string format, params object[] args)
	{
		return new ParseException(string.Format(CultureInfo.CurrentCulture, format, args), pos);
	}
}
