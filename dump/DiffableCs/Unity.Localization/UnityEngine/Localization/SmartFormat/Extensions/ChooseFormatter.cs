namespace UnityEngine.Localization.SmartFormat.Extensions;

public class ChooseFormatter : FormatterBase, IFormatterLiteralExtractor
{
	[SerializeField]
	private char m_SplitChar; //Field offset: 0x18

	public override string[] DefaultNames
	{
		 get { } //Length: 155
	}

	public char SplitChar
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	public ChooseFormatter() { }

	private static Format DetermineChosenFormat(IFormattingInfo formattingInfo, IList<Format> choiceFormats, string[] chooseOptions) { }

	public override string[] get_DefaultNames() { }

	public char get_SplitChar() { }

	public void set_SplitChar(char value) { }

	public override bool TryEvaluateFormat(IFormattingInfo formattingInfo) { }

	public void WriteAllLiterals(IFormattingInfo formattingInfo) { }

}
