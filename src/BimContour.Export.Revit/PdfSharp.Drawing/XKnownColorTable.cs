namespace PdfSharp.Drawing;

internal static class XKnownColorTable
{
	internal static uint[] ColorTable;

	public static uint KnownColorToArgb(XKnownColor color)
	{
		if (color <= XKnownColor.YellowGreen)
		{
			return ColorTable[(int)color];
		}
		return 0u;
	}

	public static bool IsKnownColor(uint argb)
	{
		for (int i = 0; i < ColorTable.Length; i++)
		{
			if (ColorTable[i] == argb)
			{
				return true;
			}
		}
		return false;
	}

	public static XKnownColor GetKnownColor(uint argb)
	{
		for (int i = 0; i < ColorTable.Length; i++)
		{
			if (ColorTable[i] == argb)
			{
				return (XKnownColor)i;
			}
		}
		return (XKnownColor)(-1);
	}

	static XKnownColorTable()
	{
		ColorTable = new uint[141];
		ColorTable[0] = 4293982463u;
		ColorTable[1] = 4294634455u;
		ColorTable[2] = 4278255615u;
		ColorTable[3] = 4286578644u;
		ColorTable[4] = 4293984255u;
		ColorTable[5] = 4294309340u;
		ColorTable[6] = 4294960324u;
		ColorTable[7] = 4278190080u;
		ColorTable[8] = 4294962125u;
		ColorTable[9] = 4278190335u;
		ColorTable[10] = 4287245282u;
		ColorTable[11] = 4289014314u;
		ColorTable[12] = 4292786311u;
		ColorTable[13] = 4284456608u;
		ColorTable[14] = 4286578432u;
		ColorTable[15] = 4291979550u;
		ColorTable[16] = 4294934352u;
		ColorTable[17] = 4284782061u;
		ColorTable[18] = 4294965468u;
		ColorTable[19] = 4292613180u;
		ColorTable[20] = 4278255615u;
		ColorTable[21] = 4278190219u;
		ColorTable[22] = 4278225803u;
		ColorTable[23] = 4290283019u;
		ColorTable[24] = 4289309097u;
		ColorTable[25] = 4278215680u;
		ColorTable[26] = 4290623339u;
		ColorTable[27] = 4287299723u;
		ColorTable[28] = 4283788079u;
		ColorTable[29] = 4294937600u;
		ColorTable[30] = 4288230092u;
		ColorTable[31] = 4287299584u;
		ColorTable[32] = 4293498490u;
		ColorTable[33] = 4287609995u;
		ColorTable[34] = 4282924427u;
		ColorTable[35] = 4281290575u;
		ColorTable[36] = 4278243025u;
		ColorTable[37] = 4287889619u;
		ColorTable[38] = 4294907027u;
		ColorTable[39] = 4278239231u;
		ColorTable[40] = 4285098345u;
		ColorTable[41] = 4280193279u;
		ColorTable[42] = 4289864226u;
		ColorTable[43] = 4294966000u;
		ColorTable[44] = 4280453922u;
		ColorTable[45] = 4294902015u;
		ColorTable[46] = 4292664540u;
		ColorTable[47] = 4294506751u;
		ColorTable[48] = 4294956800u;
		ColorTable[49] = 4292519200u;
		ColorTable[50] = 4286611584u;
		ColorTable[51] = 4278222848u;
		ColorTable[52] = 4289593135u;
		ColorTable[53] = 4293984240u;
		ColorTable[54] = 4294928820u;
		ColorTable[55] = 4291648604u;
		ColorTable[56] = 4283105410u;
		ColorTable[57] = 4294967280u;
		ColorTable[58] = 4293977740u;
		ColorTable[59] = 4293322490u;
		ColorTable[60] = 4294963445u;
		ColorTable[61] = 4286381056u;
		ColorTable[62] = 4294965965u;
		ColorTable[63] = 4289583334u;
		ColorTable[64] = 4293951616u;
		ColorTable[65] = 4292935679u;
		ColorTable[66] = 4294638290u;
		ColorTable[67] = 4292072403u;
		ColorTable[68] = 4287688336u;
		ColorTable[69] = 4294948545u;
		ColorTable[70] = 4294942842u;
		ColorTable[71] = 4280332970u;
		ColorTable[72] = 4287090426u;
		ColorTable[73] = 4286023833u;
		ColorTable[74] = 4289774814u;
		ColorTable[75] = 4294967264u;
		ColorTable[76] = 4278255360u;
		ColorTable[77] = 4281519410u;
		ColorTable[78] = 4294635750u;
		ColorTable[79] = 4294902015u;
		ColorTable[80] = 4286578688u;
		ColorTable[81] = 4284927402u;
		ColorTable[82] = 4278190285u;
		ColorTable[83] = 4290401747u;
		ColorTable[84] = 4287852763u;
		ColorTable[85] = 4282168177u;
		ColorTable[86] = 4286277870u;
		ColorTable[87] = 4278254234u;
		ColorTable[88] = 4282962380u;
		ColorTable[89] = 4291237253u;
		ColorTable[90] = 4279834992u;
		ColorTable[91] = 4294311930u;
		ColorTable[92] = 4294960353u;
		ColorTable[93] = 4294960309u;
		ColorTable[94] = 4294958765u;
		ColorTable[95] = 4278190208u;
		ColorTable[96] = 4294833638u;
		ColorTable[97] = 4286611456u;
		ColorTable[98] = 4285238819u;
		ColorTable[99] = 4294944000u;
		ColorTable[100] = 4294919424u;
		ColorTable[101] = 4292505814u;
		ColorTable[102] = 4293847210u;
		ColorTable[103] = 4288215960u;
		ColorTable[104] = 4289720046u;
		ColorTable[105] = 4292571283u;
		ColorTable[106] = 4294963157u;
		ColorTable[107] = 4294957753u;
		ColorTable[108] = 4291659071u;
		ColorTable[109] = 4294951115u;
		ColorTable[110] = 4292714717u;
		ColorTable[111] = 4289781990u;
		ColorTable[112] = 4286578816u;
		ColorTable[113] = 4294901760u;
		ColorTable[114] = 4290547599u;
		ColorTable[115] = 4282477025u;
		ColorTable[116] = 4287317267u;
		ColorTable[117] = 4294606962u;
		ColorTable[118] = 4294222944u;
		ColorTable[119] = 4281240407u;
		ColorTable[120] = 4294964718u;
		ColorTable[121] = 4288696877u;
		ColorTable[122] = 4290822336u;
		ColorTable[123] = 4287090411u;
		ColorTable[124] = 4285160141u;
		ColorTable[125] = 4285563024u;
		ColorTable[126] = 4294966010u;
		ColorTable[127] = 4278255487u;
		ColorTable[128] = 4282811060u;
		ColorTable[129] = 4291998860u;
		ColorTable[130] = 4278222976u;
		ColorTable[131] = 4292394968u;
		ColorTable[132] = 4294927175u;
		ColorTable[133] = 16777215u;
		ColorTable[134] = 4282441936u;
		ColorTable[135] = 4293821166u;
		ColorTable[136] = 4294303411u;
		ColorTable[137] = uint.MaxValue;
		ColorTable[138] = 4294309365u;
		ColorTable[139] = 4294967040u;
		ColorTable[140] = 4288335154u;
	}
}
