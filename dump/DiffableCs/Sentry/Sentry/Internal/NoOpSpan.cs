namespace Sentry.Internal;

[Nullable(0)]
[NullableContext(1)]
internal class NoOpSpan : ISpan, ISpanData, ITraceContext, IHasData, IHasTags, IHasExtra, IDisposable
{
	[CompilerGenerated]
	private static readonly ISpan <Instance>k__BackingField; //Field offset: 0x0

	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 2})]
	public IReadOnlyDictionary<string, object> Data
	{
		 get { } //Length: 78
	}

	[Nullable(2)]
	public string Description
	{
		[NullableContext(2)]
		 get { } //Length: 3
		[NullableContext(2)]
		 set { } //Length: 3
	}

	public Nullable<DateTimeOffset> EndTimestamp
	{
		 get { } //Length: 16
	}

	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 2})]
	public IReadOnlyDictionary<string, object> Extra
	{
		 get { } //Length: 78
	}

	public virtual bool IsFinished
	{
		 get { } //Length: 3
	}

	public virtual Nullable<bool> IsSampled
	{
		 get { } //Length: 3
	}

	public IReadOnlyDictionary<string, Measurement> Measurements
	{
		 get { } //Length: 78
	}

	public virtual string Operation
	{
		 get { } //Length: 18
	}

	public Nullable<SpanId> ParentSpanId
	{
		 get { } //Length: 121
	}

	public virtual SpanId SpanId
	{
		 get { } //Length: 79
	}

	public DateTimeOffset StartTimestamp
	{
		 get { } //Length: 10
	}

	public Nullable<SpanStatus> Status
	{
		 get { } //Length: 3
	}

	public IReadOnlyDictionary<string, string> Tags
	{
		 get { } //Length: 78
	}

	public virtual SentryId TraceId
	{
		 get { } //Length: 91
	}

	private static NoOpSpan() { }

	protected NoOpSpan() { }

	public void Dispose() { }

	public virtual void Finish(SpanStatus status) { }

	public virtual void Finish() { }

	public IReadOnlyDictionary<string, object> get_Data() { }

	[NullableContext(2)]
	public string get_Description() { }

	public Nullable<DateTimeOffset> get_EndTimestamp() { }

	public IReadOnlyDictionary<string, object> get_Extra() { }

	public virtual bool get_IsFinished() { }

	public virtual Nullable<bool> get_IsSampled() { }

	public IReadOnlyDictionary<string, Measurement> get_Measurements() { }

	public virtual string get_Operation() { }

	public Nullable<SpanId> get_ParentSpanId() { }

	public virtual SpanId get_SpanId() { }

	public DateTimeOffset get_StartTimestamp() { }

	public Nullable<SpanStatus> get_Status() { }

	public IReadOnlyDictionary<string, string> get_Tags() { }

	public virtual SentryId get_TraceId() { }

	public virtual SentryTraceHeader GetTraceHeader() { }

	[NullableContext(2)]
	public void set_Description(string value) { }

	public void SetExtra(string key, object value) { }

	public void SetTag(string key, string value) { }

	public virtual ISpan StartChild(string operation) { }

}
