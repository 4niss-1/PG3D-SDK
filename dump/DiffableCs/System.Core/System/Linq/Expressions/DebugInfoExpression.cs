namespace System.Linq.Expressions;

[DebuggerTypeProxy(typeof(DebugInfoExpressionProxy))]
public class DebugInfoExpression : Expression
{
	[CompilerGenerated]
	private readonly SymbolDocumentInfo <Document>k__BackingField; //Field offset: 0x10

	public SymbolDocumentInfo Document
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[ExcludeFromCodeCoverage]
	public virtual int EndLine
	{
		 get { } //Length: 39
	}

	[ExcludeFromCodeCoverage]
	public virtual bool IsClear
	{
		 get { } //Length: 39
	}

	[ExcludeFromCodeCoverage]
	public virtual int StartLine
	{
		 get { } //Length: 39
	}

	[CompilerGenerated]
	public SymbolDocumentInfo get_Document() { }

	public virtual int get_EndLine() { }

	public virtual bool get_IsClear() { }

	public virtual int get_StartLine() { }

}
