namespace UnityEngine.Localization.SmartFormat.Extensions;

public class ConditionalFormatter : FormatterBase, IFormatterLiteralExtractor
{
	private static readonly Regex _complexConditionPattern; //Field offset: 0x0

	public override string[] DefaultNames
	{
		 get { } //Length: 193
	}

	private static ConditionalFormatter() { }

	public ConditionalFormatter() { }

	public override string[] get_DefaultNames() { }

	private static bool TryEvaluateCondition(Format parameter, decimal value, out bool conditionResult, out Format outputItem) { }

	public override bool TryEvaluateFormat(IFormattingInfo formattingInfo) { }

	public void WriteAllLiterals(IFormattingInfo formattingInfo) { }

}
