namespace Sentry;

[Nullable(0)]
[NullableContext(2)]
public class SpanContext : ITraceContext
{
	[CompilerGenerated]
	private readonly SpanId <SpanId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Nullable<SpanId> <ParentSpanId>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly SentryId <TraceId>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[Nullable(1)]
	private string <Operation>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly string <Description>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly Nullable<SpanStatus> <Status>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly Nullable<bool> <IsSampled>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private Instrumenter <Instrumenter>k__BackingField; //Field offset: 0x54
	private string _origin; //Field offset: 0x58

	public string Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Instrumenter Instrumenter
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public Nullable<bool> IsSampled
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[Nullable(1)]
	public string Operation
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 5
		[CompilerGenerated]
		[NullableContext(1)]
		 set { } //Length: 13
	}

	public string Origin
	{
		 get { } //Length: 5
	}

	public Nullable<SpanId> ParentSpanId
	{
		[CompilerGenerated]
		 get { } //Length: 11
	}

	public SpanId SpanId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Nullable<SpanStatus> Status
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public SentryId TraceId
	{
		[CompilerGenerated]
		 get { } //Length: 11
	}

	[NullableContext(1)]
	public SpanContext(string operation, Nullable<SpanId> spanId = null, Nullable<SpanId> parentSpanId = null, Nullable<SentryId> traceId = null, string description = null, Nullable<SpanStatus> status = null, Nullable<bool> isSampled = null) { }

	[CompilerGenerated]
	public string get_Description() { }

	[CompilerGenerated]
	public Instrumenter get_Instrumenter() { }

	[CompilerGenerated]
	public Nullable<bool> get_IsSampled() { }

	[CompilerGenerated]
	[NullableContext(1)]
	public string get_Operation() { }

	public string get_Origin() { }

	[CompilerGenerated]
	public Nullable<SpanId> get_ParentSpanId() { }

	[CompilerGenerated]
	public SpanId get_SpanId() { }

	[CompilerGenerated]
	public Nullable<SpanStatus> get_Status() { }

	[CompilerGenerated]
	public SentryId get_TraceId() { }

	[CompilerGenerated]
	[NullableContext(1)]
	public void set_Operation(string value) { }

}
