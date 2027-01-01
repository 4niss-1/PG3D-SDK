namespace Sentry.Internal;

[Nullable(0)]
[NullableContext(1)]
internal sealed class UnsampledSpan : NoOpSpan
{
	[CompilerGenerated]
	private UnsampledTransaction <transaction>P; //Field offset: 0x10
	[CompilerGenerated]
	private readonly SpanId <SpanId>k__BackingField; //Field offset: 0x18

	public override Nullable<bool> IsSampled
	{
		 get { } //Length: 68
	}

	public override SpanId SpanId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	internal UnsampledTransaction Transaction
	{
		 get { } //Length: 5
	}

	public UnsampledSpan(UnsampledTransaction transaction, Nullable<SpanId> spanId = null) { }

	public override Nullable<bool> get_IsSampled() { }

	[CompilerGenerated]
	public override SpanId get_SpanId() { }

	internal UnsampledTransaction get_Transaction() { }

	public override SentryTraceHeader GetTraceHeader() { }

	public override ISpan StartChild(string operation) { }

}
