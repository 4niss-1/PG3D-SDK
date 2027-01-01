namespace UnityEngine.Localization.SmartFormat;

internal class SmartFormatterLiteralCharacterExtractor : SmartFormatter
{
	private IEnumerable<char> m_Characters; //Field offset: 0x40

	public SmartFormatterLiteralCharacterExtractor(SmartFormatter parent) { }

	public IEnumerable<char> ExtractLiteralsCharacters(string value) { }

	public override void Format(FormattingInfo formattingInfo) { }

}
