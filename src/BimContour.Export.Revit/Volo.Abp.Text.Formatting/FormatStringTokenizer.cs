using System;
using System.Collections.Generic;
using System.Text;

namespace Volo.Abp.Text.Formatting;

internal class FormatStringTokenizer
{
	public List<FormatStringToken> Tokenize(string format, bool includeBracketsForDynamicValues = false)
	{
		List<FormatStringToken> list = new List<FormatStringToken>();
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = false;
		for (int i = 0; i < format.Length; i++)
		{
			char c = format[i];
			switch (c)
			{
			case '{':
				if (flag)
				{
					throw new FormatException("Incorrect syntax at char " + i + "! format string can not contain nested dynamic value expression!");
				}
				flag = true;
				if (stringBuilder.Length > 0)
				{
					list.Add(new FormatStringToken(stringBuilder.ToString(), FormatStringTokenType.ConstantText));
					stringBuilder.Clear();
				}
				break;
			case '}':
			{
				if (!flag)
				{
					throw new FormatException("Incorrect syntax at char " + i + "! These is no opening brackets for the closing bracket }.");
				}
				flag = false;
				if (stringBuilder.Length <= 0)
				{
					throw new FormatException("Incorrect syntax at char " + i + "! Brackets does not containt any chars.");
				}
				string text = stringBuilder.ToString();
				if (includeBracketsForDynamicValues)
				{
					text = "{" + text + "}";
				}
				list.Add(new FormatStringToken(text, FormatStringTokenType.DynamicValue));
				stringBuilder.Clear();
				break;
			}
			default:
				stringBuilder.Append(c);
				break;
			}
		}
		if (flag)
		{
			throw new FormatException("There is no closing } char for an opened { char.");
		}
		if (stringBuilder.Length > 0)
		{
			list.Add(new FormatStringToken(stringBuilder.ToString(), FormatStringTokenType.ConstantText));
		}
		return list;
	}
}
