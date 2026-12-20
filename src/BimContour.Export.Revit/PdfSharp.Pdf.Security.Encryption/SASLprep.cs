using System.Text;
using PdfSharp.Internal;

namespace PdfSharp.Pdf.Security.Encryption;

internal class SASLprep
{
	public static string PrepareStoredString(string str)
	{
		return Prepare(str, allowUnassignedCodepoints: false);
	}

	public static string PrepareQuery(string str)
	{
		return Prepare(str, allowUnassignedCodepoints: true);
	}

	private static string Prepare(string str, bool allowUnassignedCodepoints)
	{
		StringBuilder stringBuilder = new StringBuilder();
		string text = str;
		foreach (char c in text)
		{
			if (IsNonAsciiSpace(c))
			{
				stringBuilder.Append(' ');
			}
			else if (!IsCommonlyMappedToNothing(c))
			{
				stringBuilder.Append(c);
			}
		}
		str = stringBuilder.ToString();
		string text2 = str.Normalize(NormalizationForm.FormKC);
		int length = text2.Length;
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		bool flag4 = false;
		int num;
		for (int j = 0; j < length; j += num)
		{
			char c2 = text2[j];
			int codePoint;
			if (char.IsHighSurrogate(c2))
			{
				codePoint = char.ConvertToUtf32(c2, text2[c2 + 1]);
				num = 2;
			}
			else
			{
				codePoint = c2;
				num = 1;
			}
			if (IsProhibited(codePoint))
			{
				throw _003C060d67eb_002D6b7c_002D4452_002D9a56_002D937aa72bb541_003ETH.ArgumentException_SASLprepProhibitedCharacter(codePoint, j);
			}
			if (!allowUnassignedCodepoints && IsUnassignedCodePoint(codePoint))
			{
				throw _003C060d67eb_002D6b7c_002D4452_002D9a56_002D937aa72bb541_003ETH.ArgumentException_SASLprepProhibitedUnassignedCodepoint(codePoint, j);
			}
			flag4 = IsRandAlCat(codePoint);
			if (j == 0)
			{
				flag3 = flag4;
			}
			flag |= flag4;
			flag2 |= IsLCat(codePoint);
		}
		if (flag)
		{
			if (flag2)
			{
				throw _003C060d67eb_002D6b7c_002D4452_002D9a56_002D937aa72bb541_003ETH.ArgumentException_SASLprepRandALCatAndLCatCharacters();
			}
			if (!flag3 || !flag4)
			{
				throw _003C060d67eb_002D6b7c_002D4452_002D9a56_002D937aa72bb541_003ETH.ArgumentException_SASLprepRandALCatButFirstOrLastDivergent();
			}
		}
		return text2;
	}

	private static bool IsNonAsciiSpace(char c)
	{
		switch (c)
		{
		case '\u00a0':
		case '\u1680':
		case '\u2000':
		case '\u2001':
		case '\u2002':
		case '\u2003':
		case '\u2004':
		case '\u2005':
		case '\u2006':
		case '\u2007':
		case '\u2008':
		case '\u2009':
		case '\u200a':
		case '\u200b':
		case '\u202f':
		case '\u205f':
		case '\u3000':
			return true;
		default:
			return false;
		}
	}

	private static bool IsCommonlyMappedToNothing(char c)
	{
		switch (c)
		{
		case '\u00ad':
		case '\u034f':
		case '᠆':
		case '\u180b':
		case '\u180c':
		case '\u180d':
		case '\u200b':
		case '\u200c':
		case '\u200d':
		case '\u2060':
		case '\ufe00':
		case '\ufe01':
		case '\ufe02':
		case '\ufe03':
		case '\ufe04':
		case '\ufe05':
		case '\ufe06':
		case '\ufe07':
		case '\ufe08':
		case '\ufe09':
		case '\ufe0a':
		case '\ufe0b':
		case '\ufe0c':
		case '\ufe0d':
		case '\ufe0e':
		case '\ufe0f':
		case '\ufeff':
			return true;
		default:
			return false;
		}
	}

	private static bool IsProhibited(int codePoint)
	{
		if (!IsNonAsciiSpace((char)codePoint) && !IsAsciiControlCharacter((char)codePoint) && !IsNonAsciiControlCharacter(codePoint) && !IsPrivateUseCharacter(codePoint) && !IsNonCharacterCodePoint(codePoint) && !IsSurrogateCodePoint(codePoint) && !IsInappropriateForPlainTextCharacter(codePoint) && !IsInappropriateForCanonicalRepresentationCharacter(codePoint) && !IsChangeDisplayPropertyDeprecatedCharacter(codePoint))
		{
			return IsTaggingCharacter(codePoint);
		}
		return true;
	}

	private static bool IsAsciiControlCharacter(char ch)
	{
		if (ch <= '\u001f' || ch == '\u007f')
		{
			return true;
		}
		return false;
	}

	private static bool IsNonAsciiControlCharacter(int codePoint)
	{
		switch (codePoint)
		{
		case 128:
		case 129:
		case 130:
		case 131:
		case 132:
		case 133:
		case 134:
		case 135:
		case 136:
		case 137:
		case 138:
		case 139:
		case 140:
		case 141:
		case 142:
		case 143:
		case 144:
		case 145:
		case 146:
		case 147:
		case 148:
		case 149:
		case 150:
		case 151:
		case 152:
		case 153:
		case 154:
		case 155:
		case 156:
		case 157:
		case 158:
		case 159:
		case 1757:
		case 1807:
		case 6158:
		case 8204:
		case 8205:
		case 8232:
		case 8233:
		case 8288:
		case 8289:
		case 8290:
		case 8291:
		case 8298:
		case 8299:
		case 8300:
		case 8301:
		case 8302:
		case 8303:
		case 65279:
		case 65529:
		case 65530:
		case 65531:
		case 65532:
		case 119155:
		case 119156:
		case 119157:
		case 119158:
		case 119159:
		case 119160:
		case 119161:
		case 119162:
			return true;
		default:
			return false;
		}
	}

	private static bool IsPrivateUseCharacter(int codePoint)
	{
		if (codePoint >= 983040)
		{
			if (codePoint >= 1048576)
			{
				if (codePoint <= 1114109)
				{
					goto IL_0034;
				}
			}
			else if (codePoint <= 1048573)
			{
				goto IL_0034;
			}
		}
		else if (codePoint >= 57344 && codePoint <= 63743)
		{
			goto IL_0034;
		}
		return false;
		IL_0034:
		return true;
	}

	private static bool IsNonCharacterCodePoint(int codePoint)
	{
		switch (codePoint)
		{
		case 64976:
		case 64977:
		case 64978:
		case 64979:
		case 64980:
		case 64981:
		case 64982:
		case 64983:
		case 64984:
		case 64985:
		case 64986:
		case 64987:
		case 64988:
		case 64989:
		case 64990:
		case 64991:
		case 64992:
		case 64993:
		case 64994:
		case 64995:
		case 64996:
		case 64997:
		case 64998:
		case 64999:
		case 65000:
		case 65001:
		case 65002:
		case 65003:
		case 65004:
		case 65005:
		case 65006:
		case 65007:
		case 65534:
		case 65535:
		case 131070:
		case 131071:
		case 196606:
		case 196607:
		case 262142:
		case 262143:
		case 327678:
		case 327679:
		case 393214:
		case 393215:
		case 458750:
		case 458751:
		case 524286:
		case 524287:
		case 589822:
		case 589823:
		case 655358:
		case 655359:
		case 720894:
		case 720895:
		case 786430:
		case 786431:
		case 851966:
		case 851967:
		case 917502:
		case 917503:
		case 983038:
		case 983039:
		case 1048574:
		case 1048575:
		case 1114110:
		case 1114111:
			return true;
		default:
			return false;
		}
	}

	private static bool IsSurrogateCodePoint(int codePoint)
	{
		if (codePoint >= 55296)
		{
			return codePoint <= 57343;
		}
		return false;
	}

	private static bool IsInappropriateForPlainTextCharacter(int codePoint)
	{
		if (codePoint >= 65529)
		{
			return codePoint <= 65533;
		}
		return false;
	}

	private static bool IsInappropriateForCanonicalRepresentationCharacter(int codePoint)
	{
		if (codePoint >= 12272)
		{
			return codePoint <= 12283;
		}
		return false;
	}

	private static bool IsChangeDisplayPropertyDeprecatedCharacter(int codePoint)
	{
		switch (codePoint)
		{
		case 832:
		case 833:
		case 8206:
		case 8207:
		case 8234:
		case 8235:
		case 8236:
		case 8237:
		case 8238:
		case 8298:
		case 8299:
		case 8300:
		case 8301:
		case 8302:
		case 8303:
			return true;
		default:
			return false;
		}
	}

	private static bool IsTaggingCharacter(int codePoint)
	{
		switch (codePoint)
		{
		case 917505:
		case 917536:
		case 917537:
		case 917538:
		case 917539:
		case 917540:
		case 917541:
		case 917542:
		case 917543:
		case 917544:
		case 917545:
		case 917546:
		case 917547:
		case 917548:
		case 917549:
		case 917550:
		case 917551:
		case 917552:
		case 917553:
		case 917554:
		case 917555:
		case 917556:
		case 917557:
		case 917558:
		case 917559:
		case 917560:
		case 917561:
		case 917562:
		case 917563:
		case 917564:
		case 917565:
		case 917566:
		case 917567:
		case 917568:
		case 917569:
		case 917570:
		case 917571:
		case 917572:
		case 917573:
		case 917574:
		case 917575:
		case 917576:
		case 917577:
		case 917578:
		case 917579:
		case 917580:
		case 917581:
		case 917582:
		case 917583:
		case 917584:
		case 917585:
		case 917586:
		case 917587:
		case 917588:
		case 917589:
		case 917590:
		case 917591:
		case 917592:
		case 917593:
		case 917594:
		case 917595:
		case 917596:
		case 917597:
		case 917598:
		case 917599:
		case 917600:
		case 917601:
		case 917602:
		case 917603:
		case 917604:
		case 917605:
		case 917606:
		case 917607:
		case 917608:
		case 917609:
		case 917610:
		case 917611:
		case 917612:
		case 917613:
		case 917614:
		case 917615:
		case 917616:
		case 917617:
		case 917618:
		case 917619:
		case 917620:
		case 917621:
		case 917622:
		case 917623:
		case 917624:
		case 917625:
		case 917626:
		case 917627:
		case 917628:
		case 917629:
		case 917630:
		case 917631:
			return true;
		default:
			return false;
		}
	}

	private static bool IsRandAlCat(int codePoint)
	{
		if (codePoint >= 64323)
		{
			if (codePoint >= 64914)
			{
				if (codePoint >= 65136)
				{
					if (codePoint >= 65142)
					{
						if (codePoint <= 65276)
						{
							goto IL_0274;
						}
					}
					else if (codePoint <= 65140)
					{
						goto IL_0274;
					}
				}
				else if (codePoint >= 65008)
				{
					if (codePoint <= 65020)
					{
						goto IL_0274;
					}
				}
				else if (codePoint <= 64967)
				{
					goto IL_0274;
				}
			}
			else if (codePoint >= 64467)
			{
				if (codePoint >= 64848)
				{
					if (codePoint <= 64911)
					{
						goto IL_0274;
					}
				}
				else if (codePoint <= 64829)
				{
					goto IL_0274;
				}
			}
			else if (codePoint >= 64326)
			{
				if (codePoint <= 64433)
				{
					goto IL_0274;
				}
			}
			else if (codePoint <= 64324)
			{
				goto IL_0274;
			}
		}
		else if (codePoint >= 1786)
		{
			if (codePoint >= 64287)
			{
				if (codePoint >= 64312)
				{
					if (codePoint >= 64320)
					{
						if (codePoint <= 64321)
						{
							goto IL_0274;
						}
					}
					else if (codePoint <= 64316 || codePoint == 64318)
					{
						goto IL_0274;
					}
				}
				else if (codePoint >= 64298)
				{
					if (codePoint <= 64310)
					{
						goto IL_0274;
					}
				}
				else if (codePoint <= 64296)
				{
					goto IL_0274;
				}
			}
			else if (codePoint >= 1810)
			{
				if (codePoint >= 1920)
				{
					if (codePoint <= 1957 || codePoint == 1969 || codePoint == 8207 || codePoint == 64285)
					{
						goto IL_0274;
					}
				}
				else if (codePoint <= 1836)
				{
					goto IL_0274;
				}
			}
			else if (codePoint >= 1792)
			{
				if (codePoint <= 1805 || codePoint == 1808)
				{
					goto IL_0274;
				}
			}
			else if (codePoint <= 1790)
			{
				goto IL_0274;
			}
		}
		else if (codePoint >= 1600)
		{
			if (codePoint >= 1649)
			{
				if (codePoint >= 1765)
				{
					if (codePoint <= 1766)
					{
						goto IL_0274;
					}
				}
				else if (codePoint <= 1749 || codePoint == 1757)
				{
					goto IL_0274;
				}
			}
			else if (codePoint >= 1645)
			{
				if (codePoint <= 1647)
				{
					goto IL_0274;
				}
			}
			else if (codePoint <= 1610)
			{
				goto IL_0274;
			}
		}
		else if (codePoint >= 1520)
		{
			if (codePoint >= 1569)
			{
				if (codePoint <= 1594)
				{
					goto IL_0274;
				}
			}
			else if (codePoint <= 1524 || codePoint == 1563 || codePoint == 1567)
			{
				goto IL_0274;
			}
		}
		else if (codePoint >= 1488)
		{
			if (codePoint <= 1514)
			{
				goto IL_0274;
			}
		}
		else if (codePoint == 1470 || codePoint == 1472 || codePoint == 1475)
		{
			goto IL_0274;
		}
		return false;
		IL_0274:
		return true;
	}

	private static bool IsLCat(int codePoint)
	{
		if (codePoint >= 4752)
		{
			if (codePoint >= 12445)
			{
				if (codePoint >= 66352)
				{
					if (codePoint >= 119997)
					{
						if (codePoint >= 120128)
						{
							if (codePoint >= 131072)
							{
								if (codePoint >= 983040)
								{
									if (codePoint >= 1048576)
									{
										if (codePoint <= 1114109)
										{
											goto IL_1e92;
										}
									}
									else if (codePoint <= 1048573)
									{
										goto IL_1e92;
									}
								}
								else if (codePoint >= 194560)
								{
									if (codePoint <= 195101)
									{
										goto IL_1e92;
									}
								}
								else if (codePoint <= 173782)
								{
									goto IL_1e92;
								}
							}
							else if (codePoint >= 120146)
							{
								if (codePoint >= 120488)
								{
									if (codePoint <= 120777)
									{
										goto IL_1e92;
									}
								}
								else if (codePoint <= 120483)
								{
									goto IL_1e92;
								}
							}
							else if (codePoint >= 120138)
							{
								if (codePoint <= 120144)
								{
									goto IL_1e92;
								}
							}
							else if (codePoint <= 120132 || codePoint == 120134)
							{
								goto IL_1e92;
							}
						}
						else if (codePoint >= 120077)
						{
							if (codePoint >= 120094)
							{
								if (codePoint >= 120123)
								{
									if (codePoint <= 120126)
									{
										goto IL_1e92;
									}
								}
								else if (codePoint <= 120121)
								{
									goto IL_1e92;
								}
							}
							else if (codePoint >= 120086)
							{
								if (codePoint <= 120092)
								{
									goto IL_1e92;
								}
							}
							else if (codePoint <= 120084)
							{
								goto IL_1e92;
							}
						}
						else if (codePoint >= 120005)
						{
							if (codePoint >= 120071)
							{
								if (codePoint <= 120074)
								{
									goto IL_1e92;
								}
							}
							else if (codePoint <= 120069)
							{
								goto IL_1e92;
							}
						}
						else if (codePoint >= 120002)
						{
							if (codePoint <= 120003)
							{
								goto IL_1e92;
							}
						}
						else if (codePoint <= 120000)
						{
							goto IL_1e92;
						}
					}
					else if (codePoint >= 119180)
					{
						if (codePoint >= 119966)
						{
							if (codePoint >= 119977)
							{
								if (codePoint >= 119982)
								{
									if (codePoint <= 119993 || codePoint == 119995)
									{
										goto IL_1e92;
									}
								}
								else if (codePoint <= 119980)
								{
									goto IL_1e92;
								}
							}
							else if (codePoint >= 119973)
							{
								if (codePoint <= 119974)
								{
									goto IL_1e92;
								}
							}
							else if (codePoint <= 119967 || codePoint == 119970)
							{
								goto IL_1e92;
							}
						}
						else if (codePoint >= 119808)
						{
							if (codePoint >= 119894)
							{
								if (codePoint <= 119964)
								{
									goto IL_1e92;
								}
							}
							else if (codePoint <= 119892)
							{
								goto IL_1e92;
							}
						}
						else if (codePoint >= 119214)
						{
							if (codePoint <= 119261)
							{
								goto IL_1e92;
							}
						}
						else if (codePoint <= 119209)
						{
							goto IL_1e92;
						}
					}
					else if (codePoint >= 119040)
					{
						if (codePoint >= 119146)
						{
							if (codePoint >= 119171)
							{
								if (codePoint <= 119172)
								{
									goto IL_1e92;
								}
							}
							else if (codePoint <= 119154)
							{
								goto IL_1e92;
							}
						}
						else if (codePoint >= 119082)
						{
							if (codePoint <= 119142)
							{
								goto IL_1e92;
							}
						}
						else if (codePoint <= 119078)
						{
							goto IL_1e92;
						}
					}
					else if (codePoint >= 66600)
					{
						if (codePoint >= 118784)
						{
							if (codePoint <= 119029)
							{
								goto IL_1e92;
							}
						}
						else if (codePoint <= 66637)
						{
							goto IL_1e92;
						}
					}
					else if (codePoint >= 66560)
					{
						if (codePoint <= 66597)
						{
							goto IL_1e92;
						}
					}
					else if (codePoint <= 66378)
					{
						goto IL_1e92;
					}
				}
				else if (codePoint >= 19968)
				{
					if (codePoint >= 65345)
					{
						if (codePoint >= 65490)
						{
							if (codePoint >= 66304)
							{
								if (codePoint >= 66336)
								{
									if (codePoint <= 66339)
									{
										goto IL_1e92;
									}
								}
								else if (codePoint <= 66334)
								{
									goto IL_1e92;
								}
							}
							else if (codePoint >= 65498)
							{
								if (codePoint <= 65500)
								{
									goto IL_1e92;
								}
							}
							else if (codePoint <= 65495)
							{
								goto IL_1e92;
							}
						}
						else if (codePoint >= 65474)
						{
							if (codePoint >= 65482)
							{
								if (codePoint <= 65487)
								{
									goto IL_1e92;
								}
							}
							else if (codePoint <= 65479)
							{
								goto IL_1e92;
							}
						}
						else if (codePoint >= 65382)
						{
							if (codePoint <= 65470)
							{
								goto IL_1e92;
							}
						}
						else if (codePoint <= 65370)
						{
							goto IL_1e92;
						}
					}
					else if (codePoint >= 64048)
					{
						if (codePoint >= 64275)
						{
							if (codePoint >= 65313)
							{
								if (codePoint <= 65338)
								{
									goto IL_1e92;
								}
							}
							else if (codePoint <= 64279)
							{
								goto IL_1e92;
							}
						}
						else if (codePoint >= 64256)
						{
							if (codePoint <= 64262)
							{
								goto IL_1e92;
							}
						}
						else if (codePoint <= 64106)
						{
							goto IL_1e92;
						}
					}
					else if (codePoint >= 44032)
					{
						if (codePoint >= 55296)
						{
							if (codePoint <= 64045)
							{
								goto IL_1e92;
							}
						}
						else if (codePoint <= 55203)
						{
							goto IL_1e92;
						}
					}
					else if (codePoint >= 40960)
					{
						if (codePoint <= 42124)
						{
							goto IL_1e92;
						}
					}
					else if (codePoint <= 40869)
					{
						goto IL_1e92;
					}
				}
				else if (codePoint >= 12896)
				{
					if (codePoint >= 13056)
					{
						if (codePoint >= 13280)
						{
							if (codePoint >= 13312)
							{
								if (codePoint <= 19893)
								{
									goto IL_1e92;
								}
							}
							else if (codePoint <= 13310)
							{
								goto IL_1e92;
							}
						}
						else if (codePoint >= 13179)
						{
							if (codePoint <= 13277)
							{
								goto IL_1e92;
							}
						}
						else if (codePoint <= 13174)
						{
							goto IL_1e92;
						}
					}
					else if (codePoint >= 12992)
					{
						if (codePoint >= 13008)
						{
							if (codePoint <= 13054)
							{
								goto IL_1e92;
							}
						}
						else if (codePoint <= 13003)
						{
							goto IL_1e92;
						}
					}
					else if (codePoint >= 12927)
					{
						if (codePoint <= 12976)
						{
							goto IL_1e92;
						}
					}
					else if (codePoint <= 12923)
					{
						goto IL_1e92;
					}
				}
				else if (codePoint >= 12593)
				{
					if (codePoint >= 12784)
					{
						if (codePoint >= 12832)
						{
							if (codePoint <= 12867)
							{
								goto IL_1e92;
							}
						}
						else if (codePoint <= 12828)
						{
							goto IL_1e92;
						}
					}
					else if (codePoint >= 12688)
					{
						if (codePoint <= 12727)
						{
							goto IL_1e92;
						}
					}
					else if (codePoint <= 12686)
					{
						goto IL_1e92;
					}
				}
				else if (codePoint >= 12540)
				{
					if (codePoint >= 12549)
					{
						if (codePoint <= 12588)
						{
							goto IL_1e92;
						}
					}
					else if (codePoint <= 12543)
					{
						goto IL_1e92;
					}
				}
				else if (codePoint >= 12449)
				{
					if (codePoint <= 12538)
					{
						goto IL_1e92;
					}
				}
				else if (codePoint <= 12447)
				{
					goto IL_1e92;
				}
			}
			else if (codePoint >= 7680)
			{
				if (codePoint >= 8182)
				{
					if (codePoint >= 8544)
					{
						if (codePoint >= 12321)
						{
							if (codePoint >= 12344)
							{
								if (codePoint >= 12353)
								{
									if (codePoint <= 12438)
									{
										goto IL_1e92;
									}
								}
								else if (codePoint <= 12348)
								{
									goto IL_1e92;
								}
							}
							else if (codePoint >= 12337)
							{
								if (codePoint <= 12341)
								{
									goto IL_1e92;
								}
							}
							else if (codePoint <= 12329)
							{
								goto IL_1e92;
							}
						}
						else if (codePoint >= 9372)
						{
							if (codePoint >= 12293)
							{
								if (codePoint <= 12295)
								{
									goto IL_1e92;
								}
							}
							else if (codePoint <= 9449)
							{
								goto IL_1e92;
							}
						}
						else if (codePoint >= 9014)
						{
							if (codePoint <= 9082 || codePoint == 9109)
							{
								goto IL_1e92;
							}
						}
						else if (codePoint <= 8579)
						{
							goto IL_1e92;
						}
					}
					else if (codePoint >= 8495)
					{
						if (codePoint >= 8509)
						{
							if (codePoint >= 8517)
							{
								if (codePoint <= 8521)
								{
									goto IL_1e92;
								}
							}
							else if (codePoint <= 8511)
							{
								goto IL_1e92;
							}
						}
						else if (codePoint >= 8499)
						{
							if (codePoint <= 8505)
							{
								goto IL_1e92;
							}
						}
						else if (codePoint <= 8497)
						{
							goto IL_1e92;
						}
					}
					else
					{
						if (codePoint >= 8473)
						{
							if (codePoint >= 8490)
							{
								if (codePoint > 8493)
								{
									goto IL_1e96;
								}
							}
							else if (codePoint > 8477)
							{
								switch (codePoint)
								{
								case 8484:
								case 8486:
								case 8488:
									break;
								default:
									goto IL_1e96;
								}
							}
							goto IL_1e92;
						}
						if (codePoint >= 8458)
						{
							if (codePoint <= 8467 || codePoint == 8469)
							{
								goto IL_1e92;
							}
						}
						else
						{
							if (codePoint <= 8188)
							{
								goto IL_1e92;
							}
							if (codePoint <= 8305)
							{
								if (codePoint == 8206 || codePoint == 8305)
								{
									goto IL_1e92;
								}
							}
							else if (codePoint == 8319 || codePoint == 8450 || codePoint == 8455)
							{
								goto IL_1e92;
							}
						}
					}
				}
				else if (codePoint >= 8064)
				{
					if (codePoint >= 8144)
					{
						if (codePoint >= 8160)
						{
							if (codePoint >= 8178)
							{
								if (codePoint <= 8180)
								{
									goto IL_1e92;
								}
							}
							else if (codePoint <= 8172)
							{
								goto IL_1e92;
							}
						}
						else if (codePoint >= 8150)
						{
							if (codePoint <= 8155)
							{
								goto IL_1e92;
							}
						}
						else if (codePoint <= 8147)
						{
							goto IL_1e92;
						}
					}
					else if (codePoint >= 8130)
					{
						if (codePoint >= 8134)
						{
							if (codePoint <= 8140)
							{
								goto IL_1e92;
							}
						}
						else if (codePoint <= 8132)
						{
							goto IL_1e92;
						}
					}
					else if (codePoint >= 8118)
					{
						if (codePoint <= 8124 || codePoint == 8126)
						{
							goto IL_1e92;
						}
					}
					else if (codePoint <= 8116)
					{
						goto IL_1e92;
					}
				}
				else if (codePoint >= 7968)
				{
					if (codePoint >= 8016)
					{
						if (codePoint >= 8031)
						{
							if (codePoint > 8061)
							{
								goto IL_1e96;
							}
						}
						else if (codePoint > 8023)
						{
							switch (codePoint)
							{
							case 8025:
							case 8027:
							case 8029:
								break;
							default:
								goto IL_1e96;
							}
						}
						goto IL_1e92;
					}
					if (codePoint >= 8008)
					{
						if (codePoint <= 8013)
						{
							goto IL_1e92;
						}
					}
					else if (codePoint <= 8005)
					{
						goto IL_1e92;
					}
				}
				else if (codePoint >= 7936)
				{
					if (codePoint >= 7960)
					{
						if (codePoint <= 7965)
						{
							goto IL_1e92;
						}
					}
					else if (codePoint <= 7957)
					{
						goto IL_1e92;
					}
				}
				else if (codePoint >= 7840)
				{
					if (codePoint <= 7929)
					{
						goto IL_1e92;
					}
				}
				else if (codePoint <= 7835)
				{
					goto IL_1e92;
				}
			}
			else if (codePoint >= 5792)
			{
				if (codePoint >= 6016)
				{
					if (codePoint >= 6112)
					{
						if (codePoint >= 6176)
						{
							if (codePoint >= 6272)
							{
								if (codePoint <= 6312)
								{
									goto IL_1e92;
								}
							}
							else if (codePoint <= 6263)
							{
								goto IL_1e92;
							}
						}
						else if (codePoint >= 6160)
						{
							if (codePoint <= 6169)
							{
								goto IL_1e92;
							}
						}
						else if (codePoint <= 6121)
						{
							goto IL_1e92;
						}
					}
					else if (codePoint >= 6087)
					{
						if (codePoint >= 6100)
						{
							if (codePoint <= 6106 || codePoint == 6108)
							{
								goto IL_1e92;
							}
						}
						else if (codePoint <= 6088)
						{
							goto IL_1e92;
						}
					}
					else if (codePoint >= 6078)
					{
						if (codePoint <= 6085)
						{
							goto IL_1e92;
						}
					}
					else if (codePoint <= 6070)
					{
						goto IL_1e92;
					}
				}
				else if (codePoint >= 5941)
				{
					if (codePoint >= 5984)
					{
						if (codePoint >= 5998)
						{
							if (codePoint <= 6000)
							{
								goto IL_1e92;
							}
						}
						else if (codePoint <= 5996)
						{
							goto IL_1e92;
						}
					}
					else if (codePoint >= 5952)
					{
						if (codePoint <= 5969)
						{
							goto IL_1e92;
						}
					}
					else if (codePoint <= 5942)
					{
						goto IL_1e92;
					}
				}
				else if (codePoint >= 5902)
				{
					if (codePoint >= 5920)
					{
						if (codePoint <= 5937)
						{
							goto IL_1e92;
						}
					}
					else if (codePoint <= 5905)
					{
						goto IL_1e92;
					}
				}
				else if (codePoint >= 5888)
				{
					if (codePoint <= 5900)
					{
						goto IL_1e92;
					}
				}
				else if (codePoint <= 5872)
				{
					goto IL_1e92;
				}
			}
			else if (codePoint >= 4882)
			{
				if (codePoint >= 4961)
				{
					if (codePoint >= 5121)
					{
						if (codePoint >= 5761)
						{
							if (codePoint <= 5786)
							{
								goto IL_1e92;
							}
						}
						else if (codePoint <= 5750)
						{
							goto IL_1e92;
						}
					}
					else if (codePoint >= 5024)
					{
						if (codePoint <= 5108)
						{
							goto IL_1e92;
						}
					}
					else if (codePoint <= 4988)
					{
						goto IL_1e92;
					}
				}
				else if (codePoint >= 4896)
				{
					if (codePoint >= 4936)
					{
						if (codePoint <= 4954)
						{
							goto IL_1e92;
						}
					}
					else if (codePoint <= 4934)
					{
						goto IL_1e92;
					}
				}
				else if (codePoint >= 4888)
				{
					if (codePoint <= 4894)
					{
						goto IL_1e92;
					}
				}
				else if (codePoint <= 4885)
				{
					goto IL_1e92;
				}
			}
			else if (codePoint >= 4808)
			{
				if (codePoint >= 4824)
				{
					if (codePoint >= 4848)
					{
						if (codePoint <= 4878 || codePoint == 4880)
						{
							goto IL_1e92;
						}
					}
					else if (codePoint <= 4846)
					{
						goto IL_1e92;
					}
				}
				else if (codePoint >= 4816)
				{
					if (codePoint <= 4822)
					{
						goto IL_1e92;
					}
				}
				else if (codePoint <= 4814)
				{
					goto IL_1e92;
				}
			}
			else if (codePoint >= 4792)
			{
				if (codePoint >= 4802)
				{
					if (codePoint <= 4805)
					{
						goto IL_1e92;
					}
				}
				else if (codePoint <= 4798 || codePoint == 4800)
				{
					goto IL_1e92;
				}
			}
			else if (codePoint >= 4786)
			{
				if (codePoint <= 4789)
				{
					goto IL_1e92;
				}
			}
			else if (codePoint <= 4782 || codePoint == 4784)
			{
				goto IL_1e92;
			}
		}
		else if (codePoint >= 3242)
		{
			if (codePoint >= 3732)
			{
				if (codePoint >= 4096)
				{
					if (codePoint >= 4520)
					{
						if (codePoint >= 4688)
						{
							if (codePoint >= 4704)
							{
								if (codePoint >= 4746)
								{
									if (codePoint <= 4749)
									{
										goto IL_1e92;
									}
								}
								else if (codePoint <= 4742 || codePoint == 4744)
								{
									goto IL_1e92;
								}
							}
							else if (codePoint >= 4698)
							{
								if (codePoint <= 4701)
								{
									goto IL_1e92;
								}
							}
							else if (codePoint <= 4694 || codePoint == 4696)
							{
								goto IL_1e92;
							}
						}
						else if (codePoint >= 4616)
						{
							if (codePoint >= 4682)
							{
								if (codePoint <= 4685)
								{
									goto IL_1e92;
								}
							}
							else if (codePoint <= 4678 || codePoint == 4680)
							{
								goto IL_1e92;
							}
						}
						else if (codePoint >= 4608)
						{
							if (codePoint <= 4614)
							{
								goto IL_1e92;
							}
						}
						else if (codePoint <= 4601)
						{
							goto IL_1e92;
						}
					}
					else if (codePoint >= 4256)
					{
						if (codePoint >= 4352)
						{
							if (codePoint >= 4447)
							{
								if (codePoint <= 4514)
								{
									goto IL_1e92;
								}
							}
							else if (codePoint <= 4441)
							{
								goto IL_1e92;
							}
						}
						else if (codePoint >= 4304)
						{
							if (codePoint <= 4344 || codePoint == 4347)
							{
								goto IL_1e92;
							}
						}
						else if (codePoint <= 4293)
						{
							goto IL_1e92;
						}
					}
					else if (codePoint >= 4137)
					{
						if (codePoint >= 4160)
						{
							if (codePoint <= 4183)
							{
								goto IL_1e92;
							}
						}
						else if (codePoint <= 4138 || codePoint == 4140 || codePoint == 4145 || codePoint == 4152)
						{
							goto IL_1e92;
						}
					}
					else if (codePoint >= 4131)
					{
						if (codePoint <= 4135)
						{
							goto IL_1e92;
						}
					}
					else if (codePoint <= 4129)
					{
						goto IL_1e92;
					}
				}
				else if (codePoint >= 3804)
				{
					if (codePoint >= 3913)
					{
						if (codePoint >= 4030)
						{
							if (codePoint >= 4039)
							{
								if (codePoint <= 4044 || codePoint == 4047)
								{
									goto IL_1e92;
								}
							}
							else if (codePoint <= 4037)
							{
								goto IL_1e92;
							}
						}
						else if (codePoint >= 3976)
						{
							if (codePoint <= 3979)
							{
								goto IL_1e92;
							}
						}
						else if (codePoint <= 3946 || codePoint == 3967 || codePoint == 3973)
						{
							goto IL_1e92;
						}
					}
					else if (codePoint >= 3866)
					{
						if (codePoint >= 3902)
						{
							if (codePoint <= 3911)
							{
								goto IL_1e92;
							}
						}
						else if (codePoint <= 3892 || codePoint == 3894 || codePoint == 3896)
						{
							goto IL_1e92;
						}
					}
					else if (codePoint >= 3840)
					{
						if (codePoint <= 3863)
						{
							goto IL_1e92;
						}
					}
					else if (codePoint <= 3805)
					{
						goto IL_1e92;
					}
				}
				else if (codePoint >= 3757)
				{
					if (codePoint >= 3776)
					{
						if (codePoint >= 3792)
						{
							if (codePoint <= 3801)
							{
								goto IL_1e92;
							}
						}
						else if (codePoint <= 3780 || codePoint == 3782)
						{
							goto IL_1e92;
						}
					}
					else if (codePoint >= 3762)
					{
						if (codePoint <= 3763 || codePoint == 3773)
						{
							goto IL_1e92;
						}
					}
					else if (codePoint <= 3760)
					{
						goto IL_1e92;
					}
				}
				else if (codePoint >= 3745)
				{
					if (codePoint >= 3754)
					{
						if (codePoint <= 3755)
						{
							goto IL_1e92;
						}
					}
					else if (codePoint <= 3747 || codePoint == 3749 || codePoint == 3751)
					{
						goto IL_1e92;
					}
				}
				else if (codePoint >= 3737)
				{
					if (codePoint <= 3743)
					{
						goto IL_1e92;
					}
				}
				else if (codePoint <= 3735)
				{
					goto IL_1e92;
				}
			}
			else if (codePoint >= 3424)
			{
				if (codePoint >= 3544)
				{
					if (codePoint >= 3648)
					{
						if (codePoint >= 3713)
						{
							if (codePoint >= 3719)
							{
								if (codePoint <= 3720 || codePoint == 3722 || codePoint == 3725)
								{
									goto IL_1e92;
								}
							}
							else if (codePoint <= 3714 || codePoint == 3716)
							{
								goto IL_1e92;
							}
						}
						else if (codePoint >= 3663)
						{
							if (codePoint <= 3675)
							{
								goto IL_1e92;
							}
						}
						else if (codePoint <= 3654)
						{
							goto IL_1e92;
						}
					}
					else if (codePoint >= 3585)
					{
						if (codePoint >= 3634)
						{
							if (codePoint <= 3635)
							{
								goto IL_1e92;
							}
						}
						else if (codePoint <= 3632)
						{
							goto IL_1e92;
						}
					}
					else if (codePoint >= 3570)
					{
						if (codePoint <= 3572)
						{
							goto IL_1e92;
						}
					}
					else if (codePoint <= 3551)
					{
						goto IL_1e92;
					}
				}
				else if (codePoint >= 3482)
				{
					if (codePoint >= 3520)
					{
						if (codePoint >= 3535)
						{
							if (codePoint <= 3537)
							{
								goto IL_1e92;
							}
						}
						else if (codePoint <= 3526)
						{
							goto IL_1e92;
						}
					}
					else if (codePoint >= 3507)
					{
						if (codePoint <= 3515 || codePoint == 3517)
						{
							goto IL_1e92;
						}
					}
					else if (codePoint <= 3505)
					{
						goto IL_1e92;
					}
				}
				else if (codePoint >= 3458)
				{
					if (codePoint >= 3461)
					{
						if (codePoint <= 3478)
						{
							goto IL_1e92;
						}
					}
					else if (codePoint <= 3459)
					{
						goto IL_1e92;
					}
				}
				else if (codePoint >= 3430)
				{
					if (codePoint <= 3439)
					{
						goto IL_1e92;
					}
				}
				else if (codePoint <= 3425)
				{
					goto IL_1e92;
				}
			}
			else if (codePoint >= 3330)
			{
				if (codePoint >= 3370)
				{
					if (codePoint >= 3398)
					{
						if (codePoint >= 3402)
						{
							if (codePoint <= 3404 || codePoint == 3415)
							{
								goto IL_1e92;
							}
						}
						else if (codePoint <= 3400)
						{
							goto IL_1e92;
						}
					}
					else if (codePoint >= 3390)
					{
						if (codePoint <= 3392)
						{
							goto IL_1e92;
						}
					}
					else if (codePoint <= 3385)
					{
						goto IL_1e92;
					}
				}
				else if (codePoint >= 3342)
				{
					if (codePoint >= 3346)
					{
						if (codePoint <= 3368)
						{
							goto IL_1e92;
						}
					}
					else if (codePoint <= 3344)
					{
						goto IL_1e92;
					}
				}
				else if (codePoint >= 3333)
				{
					if (codePoint <= 3340)
					{
						goto IL_1e92;
					}
				}
				else if (codePoint <= 3331)
				{
					goto IL_1e92;
				}
			}
			else if (codePoint >= 3274)
			{
				if (codePoint >= 3296)
				{
					if (codePoint >= 3302)
					{
						if (codePoint <= 3311)
						{
							goto IL_1e92;
						}
					}
					else if (codePoint <= 3297)
					{
						goto IL_1e92;
					}
				}
				else if (codePoint >= 3285)
				{
					if (codePoint <= 3286 || codePoint == 3294)
					{
						goto IL_1e92;
					}
				}
				else if (codePoint <= 3275)
				{
					goto IL_1e92;
				}
			}
			else if (codePoint >= 3264)
			{
				if (codePoint >= 3271)
				{
					if (codePoint <= 3272)
					{
						goto IL_1e92;
					}
				}
				else if (codePoint <= 3268)
				{
					goto IL_1e92;
				}
			}
			else if (codePoint >= 3253)
			{
				if (codePoint <= 3257 || codePoint == 3262)
				{
					goto IL_1e92;
				}
			}
			else if (codePoint <= 3251)
			{
				goto IL_1e92;
			}
		}
		else if (codePoint >= 2524)
		{
			if (codePoint >= 2887)
			{
				if (codePoint >= 3014)
				{
					if (codePoint >= 3125)
					{
						if (codePoint >= 3202)
						{
							if (codePoint >= 3214)
							{
								if (codePoint >= 3218)
								{
									if (codePoint <= 3240)
									{
										goto IL_1e92;
									}
								}
								else if (codePoint <= 3216)
								{
									goto IL_1e92;
								}
							}
							else if (codePoint >= 3205)
							{
								if (codePoint <= 3212)
								{
									goto IL_1e92;
								}
							}
							else if (codePoint <= 3203)
							{
								goto IL_1e92;
							}
						}
						else if (codePoint >= 3168)
						{
							if (codePoint >= 3174)
							{
								if (codePoint <= 3183)
								{
									goto IL_1e92;
								}
							}
							else if (codePoint <= 3169)
							{
								goto IL_1e92;
							}
						}
						else if (codePoint >= 3137)
						{
							if (codePoint <= 3140)
							{
								goto IL_1e92;
							}
						}
						else if (codePoint <= 3129)
						{
							goto IL_1e92;
						}
					}
					else if (codePoint >= 3077)
					{
						if (codePoint >= 3090)
						{
							if (codePoint >= 3114)
							{
								if (codePoint <= 3123)
								{
									goto IL_1e92;
								}
							}
							else if (codePoint <= 3112)
							{
								goto IL_1e92;
							}
						}
						else if (codePoint >= 3086)
						{
							if (codePoint <= 3088)
							{
								goto IL_1e92;
							}
						}
						else if (codePoint <= 3084)
						{
							goto IL_1e92;
						}
					}
					else if (codePoint >= 3047)
					{
						if (codePoint >= 3073)
						{
							if (codePoint <= 3075)
							{
								goto IL_1e92;
							}
						}
						else if (codePoint <= 3058)
						{
							goto IL_1e92;
						}
					}
					else if (codePoint >= 3018)
					{
						if (codePoint <= 3020 || codePoint == 3031)
						{
							goto IL_1e92;
						}
					}
					else if (codePoint <= 3016)
					{
						goto IL_1e92;
					}
				}
				else if (codePoint >= 2969)
				{
					if (codePoint >= 2990)
					{
						if (codePoint >= 3006)
						{
							if (codePoint >= 3009)
							{
								if (codePoint <= 3010)
								{
									goto IL_1e92;
								}
							}
							else if (codePoint <= 3007)
							{
								goto IL_1e92;
							}
						}
						else if (codePoint >= 2999)
						{
							if (codePoint <= 3001)
							{
								goto IL_1e92;
							}
						}
						else if (codePoint <= 2997)
						{
							goto IL_1e92;
						}
					}
					else if (codePoint >= 2979)
					{
						if (codePoint >= 2984)
						{
							if (codePoint <= 2986)
							{
								goto IL_1e92;
							}
						}
						else if (codePoint <= 2980)
						{
							goto IL_1e92;
						}
					}
					else if (codePoint >= 2974)
					{
						if (codePoint <= 2975)
						{
							goto IL_1e92;
						}
					}
					else if (codePoint <= 2970 || codePoint == 2972)
					{
						goto IL_1e92;
					}
				}
				else if (codePoint >= 2918)
				{
					if (codePoint >= 2958)
					{
						if (codePoint >= 2962)
						{
							if (codePoint <= 2965)
							{
								goto IL_1e92;
							}
						}
						else if (codePoint <= 2960)
						{
							goto IL_1e92;
						}
					}
					else if (codePoint >= 2949)
					{
						if (codePoint <= 2954)
						{
							goto IL_1e92;
						}
					}
					else if (codePoint <= 2928 || codePoint == 2947)
					{
						goto IL_1e92;
					}
				}
				else if (codePoint >= 2908)
				{
					if (codePoint >= 2911)
					{
						if (codePoint <= 2913)
						{
							goto IL_1e92;
						}
					}
					else if (codePoint <= 2909)
					{
						goto IL_1e92;
					}
				}
				else if (codePoint >= 2891)
				{
					if (codePoint <= 2892 || codePoint == 2903)
					{
						goto IL_1e92;
					}
				}
				else if (codePoint <= 2888)
				{
					goto IL_1e92;
				}
			}
			else if (codePoint >= 2703)
			{
				if (codePoint >= 2818)
				{
					if (codePoint >= 2858)
					{
						if (codePoint >= 2870)
						{
							if (codePoint >= 2877)
							{
								if (codePoint <= 2878 || codePoint == 2880)
								{
									goto IL_1e92;
								}
							}
							else if (codePoint <= 2873)
							{
								goto IL_1e92;
							}
						}
						else if (codePoint >= 2866)
						{
							if (codePoint <= 2867)
							{
								goto IL_1e92;
							}
						}
						else if (codePoint <= 2864)
						{
							goto IL_1e92;
						}
					}
					else if (codePoint >= 2831)
					{
						if (codePoint >= 2835)
						{
							if (codePoint <= 2856)
							{
								goto IL_1e92;
							}
						}
						else if (codePoint <= 2832)
						{
							goto IL_1e92;
						}
					}
					else if (codePoint >= 2821)
					{
						if (codePoint <= 2828)
						{
							goto IL_1e92;
						}
					}
					else if (codePoint <= 2819)
					{
						goto IL_1e92;
					}
				}
				else if (codePoint >= 2741)
				{
					if (codePoint >= 2763)
					{
						if (codePoint >= 2790)
						{
							if (codePoint <= 2799)
							{
								goto IL_1e92;
							}
						}
						else if (codePoint <= 2764 || codePoint == 2768 || codePoint == 2784)
						{
							goto IL_1e92;
						}
					}
					else if (codePoint >= 2749)
					{
						if (codePoint <= 2752 || codePoint == 2761)
						{
							goto IL_1e92;
						}
					}
					else if (codePoint <= 2745)
					{
						goto IL_1e92;
					}
				}
				else if (codePoint >= 2730)
				{
					if (codePoint >= 2738)
					{
						if (codePoint <= 2739)
						{
							goto IL_1e92;
						}
					}
					else if (codePoint <= 2736)
					{
						goto IL_1e92;
					}
				}
				else if (codePoint >= 2707)
				{
					if (codePoint <= 2728)
					{
						goto IL_1e92;
					}
				}
				else if (codePoint <= 2705)
				{
					goto IL_1e92;
				}
			}
			else if (codePoint >= 2610)
			{
				if (codePoint >= 2649)
				{
					if (codePoint >= 2674)
					{
						if (codePoint >= 2693)
						{
							if (codePoint <= 2699 || codePoint == 2701)
							{
								goto IL_1e92;
							}
						}
						else if (codePoint <= 2676 || codePoint == 2691)
						{
							goto IL_1e92;
						}
					}
					else if (codePoint >= 2662)
					{
						if (codePoint <= 2671)
						{
							goto IL_1e92;
						}
					}
					else if (codePoint <= 2652 || codePoint == 2654)
					{
						goto IL_1e92;
					}
				}
				else if (codePoint >= 2616)
				{
					if (codePoint >= 2622)
					{
						if (codePoint <= 2624)
						{
							goto IL_1e92;
						}
					}
					else if (codePoint <= 2617)
					{
						goto IL_1e92;
					}
				}
				else if (codePoint >= 2613)
				{
					if (codePoint <= 2614)
					{
						goto IL_1e92;
					}
				}
				else if (codePoint <= 2611)
				{
					goto IL_1e92;
				}
			}
			else if (codePoint >= 2565)
			{
				if (codePoint >= 2579)
				{
					if (codePoint >= 2602)
					{
						if (codePoint <= 2608)
						{
							goto IL_1e92;
						}
					}
					else if (codePoint <= 2600)
					{
						goto IL_1e92;
					}
				}
				else if (codePoint >= 2575)
				{
					if (codePoint <= 2576)
					{
						goto IL_1e92;
					}
				}
				else if (codePoint <= 2570)
				{
					goto IL_1e92;
				}
			}
			else if (codePoint >= 2534)
			{
				if (codePoint >= 2548)
				{
					if (codePoint <= 2554)
					{
						goto IL_1e92;
					}
				}
				else if (codePoint <= 2545)
				{
					goto IL_1e92;
				}
			}
			else if (codePoint >= 2527)
			{
				if (codePoint <= 2529)
				{
					goto IL_1e92;
				}
			}
			else if (codePoint <= 2525)
			{
				goto IL_1e92;
			}
		}
		else if (codePoint >= 1369)
		{
			if (codePoint >= 2437)
			{
				if (codePoint >= 2486)
				{
					if (codePoint >= 2503)
					{
						if (codePoint >= 2507)
						{
							if (codePoint <= 2508 || codePoint == 2519)
							{
								goto IL_1e92;
							}
						}
						else if (codePoint <= 2504)
						{
							goto IL_1e92;
						}
					}
					else if (codePoint >= 2494)
					{
						if (codePoint <= 2496)
						{
							goto IL_1e92;
						}
					}
					else if (codePoint <= 2489)
					{
						goto IL_1e92;
					}
				}
				else if (codePoint >= 2451)
				{
					if (codePoint >= 2474)
					{
						if (codePoint <= 2480 || codePoint == 2482)
						{
							goto IL_1e92;
						}
					}
					else if (codePoint <= 2472)
					{
						goto IL_1e92;
					}
				}
				else if (codePoint >= 2447)
				{
					if (codePoint <= 2448)
					{
						goto IL_1e92;
					}
				}
				else if (codePoint <= 2444)
				{
					goto IL_1e92;
				}
			}
			else if (codePoint >= 2377)
			{
				if (codePoint >= 2404)
				{
					if (codePoint >= 2434)
					{
						if (codePoint <= 2435)
						{
							goto IL_1e92;
						}
					}
					else if (codePoint <= 2416)
					{
						goto IL_1e92;
					}
				}
				else if (codePoint >= 2392)
				{
					if (codePoint <= 2401)
					{
						goto IL_1e92;
					}
				}
				else if (codePoint <= 2380 || codePoint == 2384)
				{
					goto IL_1e92;
				}
			}
			else if (codePoint >= 2309)
			{
				if (codePoint >= 2365)
				{
					if (codePoint <= 2368)
					{
						goto IL_1e92;
					}
				}
				else if (codePoint <= 2361)
				{
					goto IL_1e92;
				}
			}
			else if (codePoint >= 1377)
			{
				if (codePoint <= 1415 || codePoint == 1417 || codePoint == 2307)
				{
					goto IL_1e92;
				}
			}
			else if (codePoint <= 1375)
			{
				goto IL_1e92;
			}
		}
		else if (codePoint >= 931)
		{
			if (codePoint >= 1232)
			{
				if (codePoint >= 1280)
				{
					if (codePoint >= 1329)
					{
						if (codePoint <= 1366)
						{
							goto IL_1e92;
						}
					}
					else if (codePoint <= 1295)
					{
						goto IL_1e92;
					}
				}
				else if (codePoint >= 1272)
				{
					if (codePoint <= 1273)
					{
						goto IL_1e92;
					}
				}
				else if (codePoint <= 1269)
				{
					goto IL_1e92;
				}
			}
			else if (codePoint >= 1024)
			{
				if (codePoint >= 1162)
				{
					if (codePoint <= 1230)
					{
						goto IL_1e92;
					}
				}
				else if (codePoint <= 1154)
				{
					goto IL_1e92;
				}
			}
			else if (codePoint >= 976)
			{
				if (codePoint <= 1013)
				{
					goto IL_1e92;
				}
			}
			else if (codePoint <= 974)
			{
				goto IL_1e92;
			}
		}
		else if (codePoint >= 546)
		{
			if (codePoint >= 720)
			{
				if (codePoint >= 904)
				{
					if (codePoint >= 910)
					{
						if (codePoint <= 929)
						{
							goto IL_1e92;
						}
					}
					else if (codePoint <= 906 || codePoint == 908)
					{
						goto IL_1e92;
					}
				}
				else if (codePoint >= 736)
				{
					if (codePoint <= 740 || codePoint == 750 || codePoint == 890 || codePoint == 902)
					{
						goto IL_1e92;
					}
				}
				else if (codePoint <= 721)
				{
					goto IL_1e92;
				}
			}
			else if (codePoint >= 688)
			{
				if (codePoint >= 699)
				{
					if (codePoint <= 705)
					{
						goto IL_1e92;
					}
				}
				else if (codePoint <= 696)
				{
					goto IL_1e92;
				}
			}
			else if (codePoint >= 592)
			{
				if (codePoint <= 685)
				{
					goto IL_1e92;
				}
			}
			else if (codePoint <= 563)
			{
				goto IL_1e92;
			}
		}
		else if (codePoint >= 216)
		{
			if (codePoint >= 248)
			{
				if (codePoint <= 544)
				{
					goto IL_1e92;
				}
			}
			else if (codePoint <= 246)
			{
				goto IL_1e92;
			}
		}
		else if (codePoint >= 97)
		{
			if (codePoint >= 192)
			{
				if (codePoint <= 214)
				{
					goto IL_1e92;
				}
			}
			else if (codePoint <= 122 || codePoint == 170 || codePoint == 181 || codePoint == 186)
			{
				goto IL_1e92;
			}
		}
		else if (codePoint >= 65 && codePoint <= 90)
		{
			goto IL_1e92;
		}
		goto IL_1e96;
		IL_1e92:
		return true;
		IL_1e96:
		return false;
	}

	private static bool IsUnassignedCodePoint(int codePoint)
	{
		if (codePoint >= 4294)
		{
			if (codePoint >= 12589)
			{
				if (codePoint >= 65519)
				{
					if (codePoint >= 120832)
					{
						if (codePoint >= 524288)
						{
							if (codePoint >= 786432)
							{
								if (codePoint >= 917506)
								{
									if (codePoint >= 917632)
									{
										if (codePoint <= 983037)
										{
											goto IL_1e0b;
										}
									}
									else if (codePoint <= 917535)
									{
										goto IL_1e0b;
									}
								}
								else if (codePoint >= 851968)
								{
									if (codePoint <= 917501 || codePoint == 917504)
									{
										goto IL_1e0b;
									}
								}
								else if (codePoint <= 851965)
								{
									goto IL_1e0b;
								}
							}
							else if (codePoint >= 655360)
							{
								if (codePoint >= 720896)
								{
									if (codePoint <= 786429)
									{
										goto IL_1e0b;
									}
								}
								else if (codePoint <= 720893)
								{
									goto IL_1e0b;
								}
							}
							else if (codePoint >= 589824)
							{
								if (codePoint <= 655357)
								{
									goto IL_1e0b;
								}
							}
							else if (codePoint <= 589821)
							{
								goto IL_1e0b;
							}
						}
						else if (codePoint >= 262144)
						{
							if (codePoint >= 393216)
							{
								if (codePoint >= 458752)
								{
									if (codePoint <= 524285)
									{
										goto IL_1e0b;
									}
								}
								else if (codePoint <= 458749)
								{
									goto IL_1e0b;
								}
							}
							else if (codePoint >= 327680)
							{
								if (codePoint <= 393213)
								{
									goto IL_1e0b;
								}
							}
							else if (codePoint <= 327677)
							{
								goto IL_1e0b;
							}
						}
						else if (codePoint >= 195102)
						{
							if (codePoint >= 196608)
							{
								if (codePoint <= 262141)
								{
									goto IL_1e0b;
								}
							}
							else if (codePoint <= 196605)
							{
								goto IL_1e0b;
							}
						}
						else if (codePoint >= 173783)
						{
							if (codePoint <= 194559)
							{
								goto IL_1e0b;
							}
						}
						else if (codePoint <= 131069)
						{
							goto IL_1e0b;
						}
					}
					else if (codePoint >= 119262)
					{
						if (codePoint >= 120075)
						{
							if (codePoint >= 120484)
							{
								if (codePoint >= 120778)
								{
									if (codePoint <= 120781)
									{
										goto IL_1e0b;
									}
								}
								else if (codePoint <= 120487)
								{
									goto IL_1e0b;
								}
							}
							else if (codePoint >= 120135)
							{
								if (codePoint <= 120137 || codePoint == 120145)
								{
									goto IL_1e0b;
								}
							}
							else
							{
								if (codePoint <= 120076)
								{
									goto IL_1e0b;
								}
								if (codePoint <= 120093)
								{
									if (codePoint == 120085 || codePoint == 120093)
									{
										goto IL_1e0b;
									}
								}
								else if (codePoint == 120122 || codePoint == 120127 || codePoint == 120133)
								{
									goto IL_1e0b;
								}
							}
						}
						else if (codePoint >= 119971)
						{
							if (codePoint >= 119975)
							{
								if (codePoint <= 119976)
								{
									goto IL_1e0b;
								}
								if (codePoint <= 119996)
								{
									if (codePoint == 119981 || codePoint == 119994 || codePoint == 119996)
									{
										goto IL_1e0b;
									}
								}
								else if (codePoint == 120001 || codePoint == 120004 || codePoint == 120070)
								{
									goto IL_1e0b;
								}
							}
							else if (codePoint <= 119972)
							{
								goto IL_1e0b;
							}
						}
						else if (codePoint >= 119968)
						{
							if (codePoint <= 119969)
							{
								goto IL_1e0b;
							}
						}
						else if (codePoint <= 119807 || codePoint == 119893 || codePoint == 119965)
						{
							goto IL_1e0b;
						}
					}
					else if (codePoint >= 66598)
					{
						if (codePoint >= 119030)
						{
							if (codePoint >= 119079)
							{
								if (codePoint <= 119081)
								{
									goto IL_1e0b;
								}
							}
							else if (codePoint <= 119039)
							{
								goto IL_1e0b;
							}
						}
						else if (codePoint >= 66638)
						{
							if (codePoint <= 118783)
							{
								goto IL_1e0b;
							}
						}
						else if (codePoint <= 66599)
						{
							goto IL_1e0b;
						}
					}
					else if (codePoint >= 66340)
					{
						if (codePoint >= 66379)
						{
							if (codePoint <= 66559)
							{
								goto IL_1e0b;
							}
						}
						else if (codePoint <= 66351)
						{
							goto IL_1e0b;
						}
					}
					else if (codePoint >= 65536)
					{
						if (codePoint <= 66303 || codePoint == 66335)
						{
							goto IL_1e0b;
						}
					}
					else if (codePoint <= 65528)
					{
						goto IL_1e0b;
					}
				}
				else if (codePoint >= 64280)
				{
					if (codePoint >= 65095)
					{
						if (codePoint >= 65480)
						{
							if (codePoint >= 65496)
							{
								if (codePoint >= 65501)
								{
									if (codePoint <= 65503 || codePoint == 65511)
									{
										goto IL_1e0b;
									}
								}
								else if (codePoint <= 65497)
								{
									goto IL_1e0b;
								}
							}
							else if (codePoint >= 65488)
							{
								if (codePoint <= 65489)
								{
									goto IL_1e0b;
								}
							}
							else if (codePoint <= 65481)
							{
								goto IL_1e0b;
							}
						}
						else if (codePoint >= 65277)
						{
							if (codePoint >= 65471)
							{
								if (codePoint <= 65473)
								{
									goto IL_1e0b;
								}
							}
							else if (codePoint <= 65278 || codePoint == 65280)
							{
								goto IL_1e0b;
							}
						}
						else if (codePoint >= 65132)
						{
							if (codePoint <= 65135 || codePoint == 65141)
							{
								goto IL_1e0b;
							}
						}
						else if (codePoint <= 65096 || codePoint == 65107 || codePoint == 65127)
						{
							goto IL_1e0b;
						}
					}
					else if (codePoint >= 64968)
					{
						if (codePoint >= 65040)
						{
							if (codePoint >= 65060)
							{
								if (codePoint <= 65071)
								{
									goto IL_1e0b;
								}
							}
							else if (codePoint <= 65055)
							{
								goto IL_1e0b;
							}
						}
						else if (codePoint >= 65021)
						{
							if (codePoint <= 65023)
							{
								goto IL_1e0b;
							}
						}
						else if (codePoint <= 64975)
						{
							goto IL_1e0b;
						}
					}
					else if (codePoint >= 64832)
					{
						if (codePoint >= 64912)
						{
							if (codePoint <= 64913)
							{
								goto IL_1e0b;
							}
						}
						else if (codePoint <= 64847)
						{
							goto IL_1e0b;
						}
					}
					else if (codePoint >= 64434)
					{
						if (codePoint <= 64466)
						{
							goto IL_1e0b;
						}
					}
					else
					{
						if (codePoint <= 64284)
						{
							goto IL_1e0b;
						}
						if (codePoint <= 64317)
						{
							if (codePoint == 64311 || codePoint == 64317)
							{
								goto IL_1e0b;
							}
						}
						else if (codePoint == 64319 || codePoint == 64322 || codePoint == 64325)
						{
							goto IL_1e0b;
						}
					}
				}
				else if (codePoint >= 19894)
				{
					if (codePoint >= 55204)
					{
						if (codePoint >= 64107)
						{
							if (codePoint >= 64263)
							{
								if (codePoint <= 64274)
								{
									goto IL_1e0b;
								}
							}
							else if (codePoint <= 64255)
							{
								goto IL_1e0b;
							}
						}
						else if (codePoint >= 64046)
						{
							if (codePoint <= 64047)
							{
								goto IL_1e0b;
							}
						}
						else if (codePoint <= 55295)
						{
							goto IL_1e0b;
						}
					}
					else if (codePoint >= 42125)
					{
						if (codePoint >= 42183)
						{
							if (codePoint <= 44031)
							{
								goto IL_1e0b;
							}
						}
						else if (codePoint <= 42127)
						{
							goto IL_1e0b;
						}
					}
					else if (codePoint >= 40870)
					{
						if (codePoint <= 40959)
						{
							goto IL_1e0b;
						}
					}
					else if (codePoint <= 19967)
					{
						goto IL_1e0b;
					}
				}
				else if (codePoint >= 12924)
				{
					if (codePoint >= 13175)
					{
						if (codePoint >= 13278)
						{
							if (codePoint <= 13279 || codePoint == 13311)
							{
								goto IL_1e0b;
							}
						}
						else if (codePoint <= 13178)
						{
							goto IL_1e0b;
						}
					}
					else if (codePoint >= 13004)
					{
						if (codePoint <= 13007 || codePoint == 13055)
						{
							goto IL_1e0b;
						}
					}
					else if (codePoint <= 12926)
					{
						goto IL_1e0b;
					}
				}
				else if (codePoint >= 12829)
				{
					if (codePoint >= 12868)
					{
						if (codePoint <= 12880)
						{
							goto IL_1e0b;
						}
					}
					else if (codePoint <= 12831)
					{
						goto IL_1e0b;
					}
				}
				else if (codePoint >= 12728)
				{
					if (codePoint <= 12783)
					{
						goto IL_1e0b;
					}
				}
				else if (codePoint <= 12592 || codePoint == 12687)
				{
					goto IL_1e0b;
				}
			}
			else if (codePoint >= 8014)
			{
				if (codePoint >= 9291)
				{
					if (codePoint >= 10175)
					{
						if (codePoint >= 12246)
						{
							if (codePoint >= 12439)
							{
								if (codePoint >= 12544)
								{
									if (codePoint <= 12548)
									{
										goto IL_1e0b;
									}
								}
								else if (codePoint <= 12440)
								{
									goto IL_1e0b;
								}
							}
							else if (codePoint >= 12284)
							{
								if (codePoint <= 12287 || codePoint == 12352)
								{
									goto IL_1e0b;
								}
							}
							else if (codePoint <= 12271)
							{
								goto IL_1e0b;
							}
						}
						else if (codePoint >= 11008)
						{
							if (codePoint >= 12020)
							{
								if (codePoint <= 12031)
								{
									goto IL_1e0b;
								}
							}
							else if (codePoint <= 11903 || codePoint == 11930)
							{
								goto IL_1e0b;
							}
						}
						else if (codePoint >= 10220)
						{
							if (codePoint <= 10223)
							{
								goto IL_1e0b;
							}
						}
						else if (codePoint <= 10191)
						{
							goto IL_1e0b;
						}
					}
					else if (codePoint >= 9994)
					{
						if (codePoint >= 10079)
						{
							if (codePoint >= 10133)
							{
								if (codePoint <= 10135 || codePoint == 10160)
								{
									goto IL_1e0b;
								}
							}
							else if (codePoint <= 10080)
							{
								goto IL_1e0b;
							}
						}
						else if (codePoint >= 10067)
						{
							if (codePoint <= 10069 || codePoint == 10071)
							{
								goto IL_1e0b;
							}
						}
						else if (codePoint <= 9995 || codePoint == 10024 || codePoint == 10060 || codePoint == 10062)
						{
							goto IL_1e0b;
						}
					}
					else if (codePoint >= 9854)
					{
						if (codePoint >= 9866)
						{
							if (codePoint <= 9984 || codePoint == 9989)
							{
								goto IL_1e0b;
							}
						}
						else if (codePoint <= 9855)
						{
							goto IL_1e0b;
						}
					}
					else if (codePoint >= 9748)
					{
						if (codePoint <= 9749 || codePoint == 9752)
						{
							goto IL_1e0b;
						}
					}
					else if (codePoint <= 9311 || codePoint == 9471)
					{
						goto IL_1e0b;
					}
				}
				else if (codePoint >= 8335)
				{
					if (codePoint >= 8524)
					{
						if (codePoint >= 9167)
						{
							if (codePoint >= 9255)
							{
								if (codePoint <= 9279)
								{
									goto IL_1e0b;
								}
							}
							else if (codePoint <= 9215)
							{
								goto IL_1e0b;
							}
						}
						else if (codePoint >= 8580)
						{
							if (codePoint <= 8591)
							{
								goto IL_1e0b;
							}
						}
						else if (codePoint <= 8530)
						{
							goto IL_1e0b;
						}
					}
					else if (codePoint >= 8427)
					{
						if (codePoint >= 8507)
						{
							if (codePoint <= 8508)
							{
								goto IL_1e0b;
							}
						}
						else if (codePoint <= 8447)
						{
							goto IL_1e0b;
						}
					}
					else if (codePoint >= 8370)
					{
						if (codePoint <= 8399)
						{
							goto IL_1e0b;
						}
					}
					else if (codePoint <= 8351)
					{
						goto IL_1e0b;
					}
				}
				else if (codePoint >= 8275)
				{
					if (codePoint >= 8292)
					{
						if (codePoint >= 8306)
						{
							if (codePoint <= 8307)
							{
								goto IL_1e0b;
							}
						}
						else if (codePoint <= 8297)
						{
							goto IL_1e0b;
						}
					}
					else if (codePoint >= 8280)
					{
						if (codePoint <= 8286)
						{
							goto IL_1e0b;
						}
					}
					else if (codePoint <= 8278)
					{
						goto IL_1e0b;
					}
				}
				else
				{
					if (codePoint < 8148)
					{
						if (codePoint >= 8062)
						{
							if (codePoint > 8063 && codePoint != 8117 && codePoint != 8133)
							{
								goto IL_1e0f;
							}
						}
						else if (codePoint > 8015)
						{
							switch (codePoint)
							{
							case 8024:
							case 8026:
							case 8028:
							case 8030:
								break;
							default:
								goto IL_1e0f;
							}
						}
						goto IL_1e0b;
					}
					if (codePoint >= 8176)
					{
						if (codePoint <= 8177 || codePoint == 8181 || codePoint == 8191)
						{
							goto IL_1e0b;
						}
					}
					else if (codePoint <= 8149 || codePoint == 8156)
					{
						goto IL_1e0b;
					}
				}
			}
			else if (codePoint >= 5789)
			{
				if (codePoint >= 6170)
				{
					if (codePoint >= 7930)
					{
						if (codePoint >= 7966)
						{
							if (codePoint >= 8006)
							{
								if (codePoint <= 8007)
								{
									goto IL_1e0b;
								}
							}
							else if (codePoint <= 7967)
							{
								goto IL_1e0b;
							}
						}
						else if (codePoint >= 7958)
						{
							if (codePoint <= 7959)
							{
								goto IL_1e0b;
							}
						}
						else if (codePoint <= 7935)
						{
							goto IL_1e0b;
						}
					}
					else if (codePoint >= 6314)
					{
						if (codePoint >= 7836)
						{
							if (codePoint <= 7839)
							{
								goto IL_1e0b;
							}
						}
						else if (codePoint <= 7679)
						{
							goto IL_1e0b;
						}
					}
					else if (codePoint >= 6264)
					{
						if (codePoint <= 6271)
						{
							goto IL_1e0b;
						}
					}
					else if (codePoint <= 6175)
					{
						goto IL_1e0b;
					}
				}
				else if (codePoint >= 5972)
				{
					if (codePoint >= 6109)
					{
						if (codePoint >= 6122)
						{
							if (codePoint <= 6143 || codePoint == 6159)
							{
								goto IL_1e0b;
							}
						}
						else if (codePoint <= 6111)
						{
							goto IL_1e0b;
						}
					}
					else if (codePoint >= 6004)
					{
						if (codePoint <= 6015)
						{
							goto IL_1e0b;
						}
					}
					else if (codePoint <= 5983 || codePoint == 5997 || codePoint == 6001)
					{
						goto IL_1e0b;
					}
				}
				else if (codePoint >= 5909)
				{
					if (codePoint >= 5943)
					{
						if (codePoint <= 5951)
						{
							goto IL_1e0b;
						}
					}
					else if (codePoint <= 5919)
					{
						goto IL_1e0b;
					}
				}
				else if (codePoint >= 5873)
				{
					if (codePoint <= 5887 || codePoint == 5901)
					{
						goto IL_1e0b;
					}
				}
				else if (codePoint <= 5791)
				{
					goto IL_1e0b;
				}
			}
			else if (codePoint >= 4750)
			{
				if (codePoint >= 4955)
				{
					if (codePoint >= 5109)
					{
						if (codePoint >= 5751)
						{
							if (codePoint <= 5759)
							{
								goto IL_1e0b;
							}
						}
						else if (codePoint <= 5120)
						{
							goto IL_1e0b;
						}
					}
					else if (codePoint >= 4989)
					{
						if (codePoint <= 5023)
						{
							goto IL_1e0b;
						}
					}
					else if (codePoint <= 4960)
					{
						goto IL_1e0b;
					}
				}
				else if (codePoint >= 4806)
				{
					if (codePoint >= 4886)
					{
						if (codePoint <= 4887 || codePoint == 4895 || codePoint == 4935)
						{
							goto IL_1e0b;
						}
					}
					else
					{
						if (codePoint <= 4807)
						{
							goto IL_1e0b;
						}
						if (codePoint <= 4823)
						{
							if (codePoint == 4815 || codePoint == 4823)
							{
								goto IL_1e0b;
							}
						}
						else if (codePoint == 4847 || codePoint == 4879 || codePoint == 4881)
						{
							goto IL_1e0b;
						}
					}
				}
				else if (codePoint >= 4790)
				{
					if (codePoint <= 4791 || codePoint == 4799 || codePoint == 4801)
					{
						goto IL_1e0b;
					}
				}
				else if (codePoint <= 4751 || codePoint == 4783 || codePoint == 4785)
				{
					goto IL_1e0b;
				}
			}
			else if (codePoint >= 4515)
			{
				if (codePoint >= 4686)
				{
					if (codePoint >= 4702)
					{
						if (codePoint <= 4703 || codePoint == 4743 || codePoint == 4745)
						{
							goto IL_1e0b;
						}
					}
					else if (codePoint <= 4687 || codePoint == 4695 || codePoint == 4697)
					{
						goto IL_1e0b;
					}
				}
				else if (codePoint >= 4602)
				{
					if (codePoint <= 4607 || codePoint == 4615 || codePoint == 4679 || codePoint == 4681)
					{
						goto IL_1e0b;
					}
				}
				else if (codePoint <= 4519)
				{
					goto IL_1e0b;
				}
			}
			else if (codePoint >= 4348)
			{
				if (codePoint >= 4442)
				{
					if (codePoint <= 4446)
					{
						goto IL_1e0b;
					}
				}
				else if (codePoint <= 4351)
				{
					goto IL_1e0b;
				}
			}
			else if (codePoint >= 4345)
			{
				if (codePoint <= 4346)
				{
					goto IL_1e0b;
				}
			}
			else if (codePoint <= 4303)
			{
				goto IL_1e0b;
			}
		}
		else if (codePoint >= 2746)
		{
			if (codePoint >= 3287)
			{
				if (codePoint >= 3676)
				{
					if (codePoint >= 3806)
					{
						if (codePoint >= 4048)
						{
							if (codePoint >= 4154)
							{
								if (codePoint >= 4186)
								{
									if (codePoint <= 4255)
									{
										goto IL_1e0b;
									}
								}
								else if (codePoint <= 4159)
								{
									goto IL_1e0b;
								}
							}
							else if (codePoint >= 4147)
							{
								if (codePoint <= 4149)
								{
									goto IL_1e0b;
								}
							}
							else if (codePoint <= 4095 || codePoint == 4130 || codePoint == 4136 || codePoint == 4139)
							{
								goto IL_1e0b;
							}
						}
						else if (codePoint >= 3980)
						{
							if (codePoint >= 4045)
							{
								if (codePoint <= 4046)
								{
									goto IL_1e0b;
								}
							}
							else if (codePoint <= 3983 || codePoint == 3992 || codePoint == 4029)
							{
								goto IL_1e0b;
							}
						}
						else if (codePoint >= 3947)
						{
							if (codePoint <= 3952)
							{
								goto IL_1e0b;
							}
						}
						else if (codePoint <= 3839 || codePoint == 3912)
						{
							goto IL_1e0b;
						}
					}
					else if (codePoint >= 3752)
					{
						if (codePoint >= 3790)
						{
							if (codePoint >= 3802)
							{
								if (codePoint <= 3803)
								{
									goto IL_1e0b;
								}
							}
							else if (codePoint <= 3791)
							{
								goto IL_1e0b;
							}
						}
						else if (codePoint >= 3774)
						{
							if (codePoint <= 3775 || codePoint == 3781 || codePoint == 3783)
							{
								goto IL_1e0b;
							}
						}
						else if (codePoint <= 3753 || codePoint == 3756 || codePoint == 3770)
						{
							goto IL_1e0b;
						}
					}
					else if (codePoint >= 3723)
					{
						if (codePoint >= 3726)
						{
							if (codePoint <= 3731)
							{
								goto IL_1e0b;
							}
							if (codePoint <= 3744)
							{
								if (codePoint == 3736 || codePoint == 3744)
								{
									goto IL_1e0b;
								}
							}
							else if (codePoint == 3748 || codePoint == 3750)
							{
								goto IL_1e0b;
							}
						}
						else if (codePoint <= 3724)
						{
							goto IL_1e0b;
						}
					}
					else if (codePoint >= 3717)
					{
						if (codePoint <= 3718 || codePoint == 3721)
						{
							goto IL_1e0b;
						}
					}
					else if (codePoint <= 3712 || codePoint == 3715)
					{
						goto IL_1e0b;
					}
				}
				else if (codePoint >= 3440)
				{
					if (codePoint >= 3531)
					{
						if (codePoint >= 3573)
						{
							if (codePoint >= 3643)
							{
								if (codePoint <= 3646)
								{
									goto IL_1e0b;
								}
							}
							else if (codePoint <= 3584)
							{
								goto IL_1e0b;
							}
						}
						else if (codePoint >= 3552)
						{
							if (codePoint <= 3569)
							{
								goto IL_1e0b;
							}
						}
						else if (codePoint <= 3534 || codePoint == 3541 || codePoint == 3543)
						{
							goto IL_1e0b;
						}
					}
					else if (codePoint >= 3518)
					{
						if (codePoint >= 3527)
						{
							if (codePoint <= 3529)
							{
								goto IL_1e0b;
							}
						}
						else if (codePoint <= 3519)
						{
							goto IL_1e0b;
						}
					}
					else if (codePoint >= 3479)
					{
						if (codePoint <= 3481 || codePoint == 3506 || codePoint == 3516)
						{
							goto IL_1e0b;
						}
					}
					else if (codePoint <= 3457 || codePoint == 3460)
					{
						goto IL_1e0b;
					}
				}
				else if (codePoint >= 3396)
				{
					if (codePoint >= 3416)
					{
						if (codePoint >= 3426)
						{
							if (codePoint <= 3429)
							{
								goto IL_1e0b;
							}
						}
						else if (codePoint <= 3423)
						{
							goto IL_1e0b;
						}
					}
					else if (codePoint >= 3406)
					{
						if (codePoint <= 3414)
						{
							goto IL_1e0b;
						}
					}
					else if (codePoint <= 3397 || codePoint == 3401)
					{
						goto IL_1e0b;
					}
				}
				else if (codePoint >= 3312)
				{
					if (codePoint >= 3386)
					{
						if (codePoint <= 3389)
						{
							goto IL_1e0b;
						}
					}
					else
					{
						if (codePoint <= 3329)
						{
							goto IL_1e0b;
						}
						if (codePoint <= 3341)
						{
							if (codePoint == 3332 || codePoint == 3341)
							{
								goto IL_1e0b;
							}
						}
						else if (codePoint == 3345 || codePoint == 3369)
						{
							goto IL_1e0b;
						}
					}
				}
				else if (codePoint >= 3298)
				{
					if (codePoint <= 3301)
					{
						goto IL_1e0b;
					}
				}
				else if (codePoint <= 3293 || codePoint == 3295)
				{
					goto IL_1e0b;
				}
			}
			else if (codePoint >= 2966)
			{
				if (codePoint >= 3059)
				{
					if (codePoint >= 3170)
					{
						if (codePoint >= 3258)
						{
							if (codePoint >= 3278)
							{
								if (codePoint <= 3284)
								{
									goto IL_1e0b;
								}
							}
							else if (codePoint <= 3261 || codePoint == 3269 || codePoint == 3273)
							{
								goto IL_1e0b;
							}
						}
						else if (codePoint >= 3184)
						{
							if (codePoint <= 3201)
							{
								goto IL_1e0b;
							}
							if (codePoint <= 3213)
							{
								if (codePoint == 3204 || codePoint == 3213)
								{
									goto IL_1e0b;
								}
							}
							else if (codePoint == 3217 || codePoint == 3241 || codePoint == 3252)
							{
								goto IL_1e0b;
							}
						}
						else if (codePoint <= 3173)
						{
							goto IL_1e0b;
						}
					}
					else if (codePoint >= 3150)
					{
						if (codePoint >= 3159)
						{
							if (codePoint <= 3167)
							{
								goto IL_1e0b;
							}
						}
						else if (codePoint <= 3156)
						{
							goto IL_1e0b;
						}
					}
					else if (codePoint >= 3130)
					{
						if (codePoint <= 3133 || codePoint == 3141 || codePoint == 3145)
						{
							goto IL_1e0b;
						}
					}
					else
					{
						if (codePoint <= 3072)
						{
							goto IL_1e0b;
						}
						if (codePoint <= 3085)
						{
							if (codePoint == 3076 || codePoint == 3085)
							{
								goto IL_1e0b;
							}
						}
						else if (codePoint == 3089 || codePoint == 3113 || codePoint == 3124)
						{
							goto IL_1e0b;
						}
					}
				}
				else if (codePoint >= 3002)
				{
					if (codePoint >= 3022)
					{
						if (codePoint >= 3032)
						{
							if (codePoint <= 3046)
							{
								goto IL_1e0b;
							}
						}
						else if (codePoint <= 3030)
						{
							goto IL_1e0b;
						}
					}
					else if (codePoint >= 3011)
					{
						if (codePoint <= 3013 || codePoint == 3017)
						{
							goto IL_1e0b;
						}
					}
					else if (codePoint <= 3005)
					{
						goto IL_1e0b;
					}
				}
				else if (codePoint >= 2981)
				{
					if (codePoint >= 2987)
					{
						if (codePoint <= 2989 || codePoint == 2998)
						{
							goto IL_1e0b;
						}
					}
					else if (codePoint <= 2983)
					{
						goto IL_1e0b;
					}
				}
				else if (codePoint >= 2976)
				{
					if (codePoint <= 2978)
					{
						goto IL_1e0b;
					}
				}
				else if (codePoint <= 2968 || codePoint == 2971 || codePoint == 2973)
				{
					goto IL_1e0b;
				}
			}
			else if (codePoint >= 2874)
			{
				if (codePoint >= 2904)
				{
					if (codePoint >= 2929)
					{
						if (codePoint >= 2955)
						{
							if (codePoint <= 2957 || codePoint == 2961)
							{
								goto IL_1e0b;
							}
						}
						else if (codePoint <= 2945 || codePoint == 2948)
						{
							goto IL_1e0b;
						}
					}
					else if (codePoint >= 2914)
					{
						if (codePoint <= 2917)
						{
							goto IL_1e0b;
						}
					}
					else if (codePoint <= 2907 || codePoint == 2910)
					{
						goto IL_1e0b;
					}
				}
				else if (codePoint >= 2889)
				{
					if (codePoint >= 2894)
					{
						if (codePoint <= 2901)
						{
							goto IL_1e0b;
						}
					}
					else if (codePoint <= 2890)
					{
						goto IL_1e0b;
					}
				}
				else if (codePoint >= 2884)
				{
					if (codePoint <= 2886)
					{
						goto IL_1e0b;
					}
				}
				else if (codePoint <= 2875)
				{
					goto IL_1e0b;
				}
			}
			else if (codePoint >= 2800)
			{
				if (codePoint >= 2833)
				{
					if (codePoint >= 2868)
					{
						if (codePoint <= 2869)
						{
							goto IL_1e0b;
						}
					}
					else if (codePoint <= 2834 || codePoint == 2857 || codePoint == 2865)
					{
						goto IL_1e0b;
					}
				}
				else if (codePoint >= 2829)
				{
					if (codePoint <= 2830)
					{
						goto IL_1e0b;
					}
				}
				else if (codePoint <= 2816 || codePoint == 2820)
				{
					goto IL_1e0b;
				}
			}
			else if (codePoint >= 2769)
			{
				if (codePoint >= 2785)
				{
					if (codePoint <= 2789)
					{
						goto IL_1e0b;
					}
				}
				else if (codePoint <= 2783)
				{
					goto IL_1e0b;
				}
			}
			else if (codePoint >= 2766)
			{
				if (codePoint <= 2767)
				{
					goto IL_1e0b;
				}
			}
			else if (codePoint <= 2747 || codePoint == 2758 || codePoint == 2762)
			{
				goto IL_1e0b;
			}
		}
		else if (codePoint >= 1525)
		{
			if (codePoint >= 2490)
			{
				if (codePoint >= 2571)
				{
					if (codePoint >= 2633)
					{
						if (codePoint >= 2655)
						{
							if (codePoint >= 2677)
							{
								if (codePoint <= 2688)
								{
									goto IL_1e0b;
								}
								if (codePoint <= 2702)
								{
									if (codePoint == 2692 || codePoint == 2700 || codePoint == 2702)
									{
										goto IL_1e0b;
									}
								}
								else if (codePoint <= 2729)
								{
									if (codePoint == 2706 || codePoint == 2729)
									{
										goto IL_1e0b;
									}
								}
								else if (codePoint == 2737 || codePoint == 2740)
								{
									goto IL_1e0b;
								}
							}
							else if (codePoint <= 2661)
							{
								goto IL_1e0b;
							}
						}
						else if (codePoint >= 2638)
						{
							if (codePoint <= 2648 || codePoint == 2653)
							{
								goto IL_1e0b;
							}
						}
						else if (codePoint <= 2634)
						{
							goto IL_1e0b;
						}
					}
					else if (codePoint >= 2618)
					{
						if (codePoint >= 2627)
						{
							if (codePoint <= 2630)
							{
								goto IL_1e0b;
							}
						}
						else if (codePoint <= 2619 || codePoint == 2621)
						{
							goto IL_1e0b;
						}
					}
					else if (codePoint >= 2577)
					{
						if (codePoint <= 2578)
						{
							goto IL_1e0b;
						}
						if (codePoint <= 2609)
						{
							if (codePoint == 2601 || codePoint == 2609)
							{
								goto IL_1e0b;
							}
						}
						else if (codePoint == 2612 || codePoint == 2615)
						{
							goto IL_1e0b;
						}
					}
					else if (codePoint <= 2574)
					{
						goto IL_1e0b;
					}
				}
				else if (codePoint >= 2520)
				{
					if (codePoint >= 2555)
					{
						if (codePoint >= 2563)
						{
							if (codePoint <= 2564)
							{
								goto IL_1e0b;
							}
						}
						else if (codePoint <= 2561)
						{
							goto IL_1e0b;
						}
					}
					else if (codePoint >= 2532)
					{
						if (codePoint <= 2533)
						{
							goto IL_1e0b;
						}
					}
					else if (codePoint <= 2523 || codePoint == 2526)
					{
						goto IL_1e0b;
					}
				}
				else if (codePoint >= 2505)
				{
					if (codePoint >= 2510)
					{
						if (codePoint <= 2518)
						{
							goto IL_1e0b;
						}
					}
					else if (codePoint <= 2506)
					{
						goto IL_1e0b;
					}
				}
				else if (codePoint >= 2501)
				{
					if (codePoint <= 2502)
					{
						goto IL_1e0b;
					}
				}
				else if (codePoint <= 2491 || codePoint == 2493)
				{
					goto IL_1e0b;
				}
			}
			else if (codePoint >= 1970)
			{
				if (codePoint >= 2417)
				{
					if (codePoint >= 2449)
					{
						if (codePoint >= 2483)
						{
							if (codePoint <= 2485)
							{
								goto IL_1e0b;
							}
						}
						else if (codePoint <= 2450 || codePoint == 2473 || codePoint == 2481)
						{
							goto IL_1e0b;
						}
					}
					else if (codePoint >= 2445)
					{
						if (codePoint <= 2446)
						{
							goto IL_1e0b;
						}
					}
					else if (codePoint <= 2432 || codePoint == 2436)
					{
						goto IL_1e0b;
					}
				}
				else if (codePoint >= 2382)
				{
					if (codePoint >= 2389)
					{
						if (codePoint <= 2391)
						{
							goto IL_1e0b;
						}
					}
					else if (codePoint <= 2383)
					{
						goto IL_1e0b;
					}
				}
				else if (codePoint >= 2362)
				{
					if (codePoint <= 2363)
					{
						goto IL_1e0b;
					}
				}
				else if (codePoint <= 2304 || codePoint == 2308)
				{
					goto IL_1e0b;
				}
			}
			else if (codePoint >= 1622)
			{
				if (codePoint >= 1837)
				{
					if (codePoint >= 1867)
					{
						if (codePoint <= 1919)
						{
							goto IL_1e0b;
						}
					}
					else if (codePoint <= 1839)
					{
						goto IL_1e0b;
					}
				}
				else if (codePoint >= 1774)
				{
					if (codePoint <= 1775 || codePoint == 1791 || codePoint == 1806)
					{
						goto IL_1e0b;
					}
				}
				else if (codePoint <= 1631)
				{
					goto IL_1e0b;
				}
			}
			else if (codePoint >= 1564)
			{
				if (codePoint >= 1595)
				{
					if (codePoint <= 1599)
					{
						goto IL_1e0b;
					}
				}
				else if (codePoint <= 1566 || codePoint == 1568)
				{
					goto IL_1e0b;
				}
			}
			else if (codePoint >= 1549)
			{
				if (codePoint <= 1562)
				{
					goto IL_1e0b;
				}
			}
			else if (codePoint <= 1547)
			{
				goto IL_1e0b;
			}
		}
		else if (codePoint >= 1015)
		{
			if (codePoint >= 1367)
			{
				if (codePoint >= 1477)
				{
					if (codePoint >= 1515)
					{
						if (codePoint <= 1519)
						{
							goto IL_1e0b;
						}
					}
					else if (codePoint <= 1487)
					{
						goto IL_1e0b;
					}
				}
				else if (codePoint >= 1419)
				{
					if (codePoint <= 1424 || codePoint == 1442 || codePoint == 1466)
					{
						goto IL_1e0b;
					}
				}
				else if (codePoint <= 1368 || codePoint == 1376 || codePoint == 1416)
				{
					goto IL_1e0b;
				}
			}
			else if (codePoint >= 1274)
			{
				if (codePoint >= 1296)
				{
					if (codePoint <= 1328)
					{
						goto IL_1e0b;
					}
				}
				else if (codePoint <= 1279)
				{
					goto IL_1e0b;
				}
			}
			else if (codePoint >= 1270)
			{
				if (codePoint <= 1271)
				{
					goto IL_1e0b;
				}
			}
			else if (codePoint <= 1023 || codePoint == 1159 || codePoint == 1231)
			{
				goto IL_1e0b;
			}
		}
		else if (codePoint >= 880)
		{
			if (codePoint >= 891)
			{
				if (codePoint >= 895)
				{
					if (codePoint <= 899)
					{
						goto IL_1e0b;
					}
					if (codePoint <= 909)
					{
						if (codePoint == 907 || codePoint == 909)
						{
							goto IL_1e0b;
						}
					}
					else if (codePoint == 930 || codePoint == 975)
					{
						goto IL_1e0b;
					}
				}
				else if (codePoint <= 893)
				{
					goto IL_1e0b;
				}
			}
			else if (codePoint >= 886)
			{
				if (codePoint <= 889)
				{
					goto IL_1e0b;
				}
			}
			else if (codePoint <= 883)
			{
				goto IL_1e0b;
			}
		}
		else if (codePoint >= 751)
		{
			if (codePoint >= 848)
			{
				if (codePoint <= 863)
				{
					goto IL_1e0b;
				}
			}
			else if (codePoint <= 767)
			{
				goto IL_1e0b;
			}
		}
		else if (codePoint >= 686)
		{
			if (codePoint <= 687)
			{
				goto IL_1e0b;
			}
		}
		else if (codePoint >= 564)
		{
			if (codePoint <= 591)
			{
				goto IL_1e0b;
			}
		}
		else if (codePoint == 545)
		{
			goto IL_1e0b;
		}
		goto IL_1e0f;
		IL_1e0b:
		return true;
		IL_1e0f:
		return false;
	}
}
