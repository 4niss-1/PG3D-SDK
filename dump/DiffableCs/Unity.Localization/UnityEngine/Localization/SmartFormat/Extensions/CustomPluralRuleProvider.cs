namespace UnityEngine.Localization.SmartFormat.Extensions;

public class CustomPluralRuleProvider : IFormatProvider
{
	private readonly PluralRuleDelegate _pluralRule; //Field offset: 0x10

	public CustomPluralRuleProvider(PluralRuleDelegate pluralRule) { }

	public object GetFormat(Type formatType) { }

	public PluralRuleDelegate GetPluralRule() { }

}
