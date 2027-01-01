namespace UnityEngine.Localization.SmartFormat.Extensions;

public class PluralLocalizationFormatter : FormatterBase, IFormatterLiteralExtractor
{
	[SerializeField]
	private string m_DefaultTwoLetterISOLanguageName; //Field offset: 0x18
	private PluralRuleDelegate m_DefaultPluralRule; //Field offset: 0x20

	public override string[] DefaultNames
	{
		 get { } //Length: 193
	}

	public string DefaultTwoLetterISOLanguageName
	{
		 get { } //Length: 5
		 set { } //Length: 117
	}

	public PluralLocalizationFormatter() { }

	public override string[] get_DefaultNames() { }

	public string get_DefaultTwoLetterISOLanguageName() { }

	protected virtual PluralRuleDelegate GetPluralRule(IFormattingInfo formattingInfo) { }

	public void set_DefaultTwoLetterISOLanguageName(string value) { }

	public override bool TryEvaluateFormat(IFormattingInfo formattingInfo) { }

	public void WriteAllLiterals(IFormattingInfo formattingInfo) { }

}
