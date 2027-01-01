namespace UnityEngine.Localization.SmartFormat.Extensions;

public class ListFormatter : FormatterBase, ISource, IFormatterLiteralExtractor
{
	[CompilerGenerated]
	private static int <CollectionIndex>k__BackingField; //Field offset: 0x0
	[HideInInspector]
	[SerializeReference]
	private SmartSettings m_SmartSettings; //Field offset: 0x18

	private static int CollectionIndex
	{
		[CompilerGenerated]
		 get { } //Length: 77
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public override string[] DefaultNames
	{
		 get { } //Length: 193
	}

	private static ListFormatter() { }

	public ListFormatter(SmartFormatter formatter) { }

	[CompilerGenerated]
	private static int get_CollectionIndex() { }

	public override string[] get_DefaultNames() { }

	[CompilerGenerated]
	private static void set_CollectionIndex(int value) { }

	public override bool TryEvaluateFormat(IFormattingInfo formattingInfo) { }

	public bool TryEvaluateSelector(ISelectorInfo selectorInfo) { }

	public void WriteAllLiterals(IFormattingInfo formattingInfo) { }

}
