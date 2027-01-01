namespace Sentry.Internal;

[Nullable(0)]
[NullableContext(2)]
internal class RealStackFrame : IStackFrame
{
	[Nullable(1)]
	private readonly StackFrame _frame; //Field offset: 0x10

	public StackFrame Frame
	{
		 get { } //Length: 5
	}

	[NullableContext(1)]
	public RealStackFrame(StackFrame frame) { }

	public StackFrame get_Frame() { }

	public int GetFileColumnNumber() { }

	public int GetFileLineNumber() { }

	public string GetFileName() { }

	public int GetILOffset() { }

	[UnconditionalSuppressMessage("Trimming", "IL2026: RequiresUnreferencedCode", Justification = "Non-trimmable code is avoided at runtime")]
	public MethodBase GetMethod() { }

	public bool HasNativeImage() { }

	[NullableContext(1)]
	public override string ToString() { }

}
