namespace Sentry.Internal;

[Nullable(0)]
[NullableContext(1)]
internal sealed class UnsampledTransaction : NoOpTransaction
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 0})]
		public static Action<Scope, UnsampledTransaction> <>9__38_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal void <Finish>b__38_0(Scope scope, UnsampledTransaction transactionTracer) { }

	}

	private readonly ConcurrentBagLite<ISpan> _spans; //Field offset: 0x10
	private readonly IHub _hub; //Field offset: 0x18
	private readonly ITransactionContext _context; //Field offset: 0x20
	[Nullable(2)]
	private readonly SentryOptions _options; //Field offset: 0x28
	private InterlockedBoolean _isFinished; //Field offset: 0x30
	[CompilerGenerated]
	[Nullable(2)]
	private DynamicSamplingContext <DynamicSamplingContext>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private Nullable<double> <SampleRate>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private Nullable<double> <SampleRand>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private Nullable<DiscardReason> <DiscardReason>k__BackingField; //Field offset: 0x60

	public Nullable<DiscardReason> DiscardReason
	{
		[CompilerGenerated]
		 get { } //Length: 11
		[CompilerGenerated]
		 set { } //Length: 86
	}

	[Nullable(2)]
	internal DynamicSamplingContext DynamicSamplingContext
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 5
		[CompilerGenerated]
		[NullableContext(2)]
		 set { } //Length: 13
	}

	public override bool IsFinished
	{
		 get { } //Length: 25
	}

	public override Nullable<bool> IsSampled
	{
		 get { } //Length: 68
	}

	public override string Name
	{
		 get { } //Length: 70
		 set { } //Length: 3
	}

	public override string Operation
	{
		 get { } //Length: 73
	}

	public Nullable<double> SampleRand
	{
		[CompilerGenerated]
		 get { } //Length: 11
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Nullable<double> SampleRate
	{
		[CompilerGenerated]
		 get { } //Length: 11
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public override SpanId SpanId
	{
		 get { } //Length: 70
	}

	public override IReadOnlyCollection<ISpan> Spans
	{
		 get { } //Length: 5
	}

	public override SentryId TraceId
	{
		 get { } //Length: 207
	}

	public UnsampledTransaction(IHub hub, ITransactionContext context) { }

	public override void Finish(SpanStatus status) { }

	public override void Finish() { }

	[CompilerGenerated]
	public Nullable<DiscardReason> get_DiscardReason() { }

	[CompilerGenerated]
	[NullableContext(2)]
	internal DynamicSamplingContext get_DynamicSamplingContext() { }

	public override bool get_IsFinished() { }

	public override Nullable<bool> get_IsSampled() { }

	public override string get_Name() { }

	public override string get_Operation() { }

	[CompilerGenerated]
	public Nullable<double> get_SampleRand() { }

	[CompilerGenerated]
	public Nullable<double> get_SampleRate() { }

	public override SpanId get_SpanId() { }

	public override IReadOnlyCollection<ISpan> get_Spans() { }

	public override SentryId get_TraceId() { }

	public override SentryTraceHeader GetTraceHeader() { }

	private void ReleaseSpans() { }

	[CompilerGenerated]
	public void set_DiscardReason(Nullable<DiscardReason> value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	internal void set_DynamicSamplingContext(DynamicSamplingContext value) { }

	public override void set_Name(string value) { }

	[CompilerGenerated]
	public void set_SampleRand(Nullable<double> value) { }

	[CompilerGenerated]
	public void set_SampleRate(Nullable<double> value) { }

	public override ISpan StartChild(string operation) { }

}
