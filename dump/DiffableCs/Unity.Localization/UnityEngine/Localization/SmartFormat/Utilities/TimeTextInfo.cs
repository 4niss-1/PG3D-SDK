namespace UnityEngine.Localization.SmartFormat.Utilities;

public class TimeTextInfo
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static PluralRuleDelegate <>9__15_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal int <.ctor>b__15_0(decimal d, int c) { }

	}

	private readonly string[] d; //Field offset: 0x10
	private readonly string[] day; //Field offset: 0x18
	private readonly string[] h; //Field offset: 0x20
	private readonly string[] hour; //Field offset: 0x28
	private readonly string lessThan; //Field offset: 0x30
	private readonly string[] m; //Field offset: 0x38
	private readonly string[] millisecond; //Field offset: 0x40
	private readonly string[] minute; //Field offset: 0x48
	private readonly string[] ms; //Field offset: 0x50
	private readonly PluralRuleDelegate PluralRule; //Field offset: 0x58
	private readonly string[] s; //Field offset: 0x60
	private readonly string[] second; //Field offset: 0x68
	private readonly string[] w; //Field offset: 0x70
	private readonly string[] week; //Field offset: 0x78

	public TimeTextInfo(PluralRuleDelegate pluralRule, string[] week, string[] day, string[] hour, string[] minute, string[] second, string[] millisecond, string[] w, string[] d, string[] h, string[] m, string[] s, string[] ms, string lessThan) { }

	public TimeTextInfo(string week, string day, string hour, string minute, string second, string millisecond, string lessThan) { }

	public string GetLessThanText(string minimumValue) { }

	public virtual string GetUnitText(TimeSpanFormatOptions unit, int value, bool abbr) { }

	private static string GetValue(PluralRuleDelegate pluralRule, int value, string[] units) { }

}
