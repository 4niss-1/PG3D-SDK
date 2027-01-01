namespace Sentry;

[Nullable(0)]
[NullableContext(1)]
internal class DynamicSamplingContext
{
	private readonly Dictionary<string, string> _items; //Field offset: 0x10

	public bool IsEmpty
	{
		 get { } //Length: 76
	}

	public IReadOnlyDictionary<string, string> Items
	{
		 get { } //Length: 5
	}

	private DynamicSamplingContext(Dictionary<string, string> items) { }

	[NullableContext(2)]
	private DynamicSamplingContext(SentryId traceId, string publicKey, Nullable<bool> sampled, Nullable<double> sampleRate = null, Nullable<double> sampleRand = null, string release = null, string environment = null, string transactionName = null, IReplaySession replaySession = null, string orgId = null) { }

	[NullableContext(2)]
	public static DynamicSamplingContext CreateFromBaggageHeader(BaggageHeader baggage, IReplaySession replaySession) { }

	public static DynamicSamplingContext CreateFromPropagationContext(SentryPropagationContext propagationContext, SentryOptions options, IReplaySession replaySession) { }

	public static DynamicSamplingContext CreateFromTransaction(TransactionTracer transaction, SentryOptions options, IReplaySession replaySession) { }

	public static DynamicSamplingContext CreateFromUnsampledTransaction(UnsampledTransaction transaction, SentryOptions options, IReplaySession replaySession) { }

	public bool get_IsEmpty() { }

	public IReadOnlyDictionary<string, string> get_Items() { }

	[NullableContext(2)]
	public void SetReplayId(IReplaySession replaySession) { }

	public void SetSampleRate(double sampleRate) { }

	public BaggageHeader ToBaggageHeader() { }

}
