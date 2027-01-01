namespace System.Diagnostics;

[Nullable(0)]
[NullableContext(1)]
internal class EnhancedStackFrame : StackFrame
{
	[Nullable(2)]
	private readonly string _fileName; //Field offset: 0x48
	private readonly int _lineNumber; //Field offset: 0x50
	private readonly int _colNumber; //Field offset: 0x54
	[CompilerGenerated]
	private readonly StackFrame <StackFrame>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly ResolvedMethod <MethodInfo>k__BackingField; //Field offset: 0x60

	internal bool IsRecursive
	{
		 set { } //Length: 26
	}

	public ResolvedMethod MethodInfo
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public StackFrame StackFrame
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	internal EnhancedStackFrame(StackFrame stackFrame, ResolvedMethod methodInfo, string fileName, int lineNumber, int colNumber) { }

	[CompilerGenerated]
	public ResolvedMethod get_MethodInfo() { }

	[CompilerGenerated]
	public StackFrame get_StackFrame() { }

	public override int GetFileColumnNumber() { }

	public override int GetFileLineNumber() { }

	[NullableContext(2)]
	public override string GetFileName() { }

	public override int GetILOffset() { }

	[NullableContext(2)]
	public override MethodBase GetMethod() { }

	public override int GetNativeOffset() { }

	internal bool IsEquivalent(ResolvedMethod methodInfo, string fileName, int lineNumber, int colNumber) { }

	internal void set_IsRecursive(bool value) { }

	public override string ToString() { }

}
