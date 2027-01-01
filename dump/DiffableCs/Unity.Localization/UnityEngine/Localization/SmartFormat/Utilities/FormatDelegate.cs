namespace UnityEngine.Localization.SmartFormat.Utilities;

public class FormatDelegate : IFormattable
{
	private readonly Func<string, string> getFormat1; //Field offset: 0x10
	private readonly Func<string, IFormatProvider, string> getFormat2; //Field offset: 0x18

	public FormatDelegate(Func<string, string> getFormat) { }

	public FormatDelegate(Func<string, IFormatProvider, string> getFormat) { }

	public string ToString(string format, IFormatProvider formatProvider) { }

}
