namespace Sentry;

[Nullable(0)]
[NullableContext(1)]
public class TransactionContext : SpanContext, ITransactionContext, ITraceContext
{
	[CompilerGenerated]
	private string <Name>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private TransactionNameSource <NameSource>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly Nullable<bool> <IsParentSampled>k__BackingField; //Field offset: 0x6C

	public string Name
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public TransactionNameSource NameSource
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public TransactionContext(string name, string operation, Nullable<SpanId> spanId = null, Nullable<SpanId> parentSpanId = null, Nullable<SentryId> traceId = null, string description = "", Nullable<SpanStatus> status = null, Nullable<bool> isSampled = null, Nullable<bool> isParentSampled = null, TransactionNameSource nameSource = 0) { }

	internal TransactionContext(string name, string operation, SentryTraceHeader traceHeader) { }

	[CompilerGenerated]
	public string get_Name() { }

	[CompilerGenerated]
	public TransactionNameSource get_NameSource() { }

	[CompilerGenerated]
	public void set_Name(string value) { }

	[CompilerGenerated]
	public void set_NameSource(TransactionNameSource value) { }

}
