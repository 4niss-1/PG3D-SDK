namespace Sentry.Protocol.Envelopes;

[Nullable(0)]
[NullableContext(1)]
public sealed class EnvelopeItem : ISerializable, IDisposable
{
	[CompilerGenerated]
	private static class <>O
	{
		[Nullable(0)]
		public static Func<JsonElement, Dictionary<string, object>> <0>__GetDictionaryOrNull; //Field offset: 0x0
		[Nullable(0)]
		public static Func<JsonElement, SentryEvent> <1>__FromJson; //Field offset: 0x8
		[Nullable(0)]
		public static Func<JsonElement, SentryTransaction> <2>__FromJson; //Field offset: 0x10
		[Nullable(0)]
		public static Func<JsonElement, SessionUpdate> <3>__FromJson; //Field offset: 0x18
		[Nullable(0)]
		public static Func<JsonElement, ClientReport> <4>__FromJson; //Field offset: 0x20

	}

	[CompilerGenerated]
	private struct <BufferPayloadAsync>d__30 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<MemoryStream> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public EnvelopeItem <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public IDiagnosticLogger logger; //Field offset: 0x28
		public CancellationToken cancellationToken; //Field offset: 0x30
		[Nullable(0)]
		private MemoryStream <buffer>5__2; //Field offset: 0x38
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x40

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <DeserializeAsync>d__52 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<EnvelopeItem> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public Stream stream; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 2})]
		private Dictionary<string, object> <header>5__2; //Field offset: 0x30
		[Nullable(0)]
		private ISerializable <payload>5__3; //Field offset: 0x38
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1, 2})]
		private ConfiguredTaskAwaiter<Dictionary<string, object>> <>u__1; //Field offset: 0x40
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private ConfiguredTaskAwaiter<ISerializable> <>u__2; //Field offset: 0x50
		private ConfiguredTaskAwaiter <>u__3; //Field offset: 0x60

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <DeserializeHeaderAsync>d__50 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 1, 2})]
		public AsyncTaskMethodBuilder<Dictionary<string, object>> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public Stream stream; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private ConfiguredTaskAwaiter<byte[]> <>u__1; //Field offset: 0x30

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <DeserializePayloadAsync>d__51 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<ISerializable> <>t__builder; //Field offset: 0x8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 2})]
		public IReadOnlyDictionary<string, object> header; //Field offset: 0x20
		[Nullable(0)]
		public Stream stream; //Field offset: 0x28
		public CancellationToken cancellationToken; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private ConfiguredTaskAwaiter<byte[]> <>u__1; //Field offset: 0x38

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SerializeAsync>d__34 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public EnvelopeItem <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public IDiagnosticLogger logger; //Field offset: 0x28
		public CancellationToken cancellationToken; //Field offset: 0x30
		[Nullable(0)]
		public Stream stream; //Field offset: 0x38
		[Nullable(0)]
		private MemoryStream <payloadBuffer>5__2; //Field offset: 0x40
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private ConfiguredTaskAwaiter<MemoryStream> <>u__1; //Field offset: 0x48
		[Nullable(0)]
		private MemoryStream <>7__wrap2; //Field offset: 0x58
		private ConfiguredTaskAwaiter <>u__2; //Field offset: 0x60

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SerializeHeaderAsync>d__32 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public Stream stream; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 2})]
		public IReadOnlyDictionary<string, object> header; //Field offset: 0x28
		[Nullable(0)]
		public IDiagnosticLogger logger; //Field offset: 0x30
		public CancellationToken cancellationToken; //Field offset: 0x38
		private ConfiguredAsyncDisposable <>7__wrap1; //Field offset: 0x40
		[Nullable(0)]
		private object <>7__wrap2; //Field offset: 0x50
		private int <>7__wrap3; //Field offset: 0x58
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x60
		private ConfiguredValueTaskAwaiter <>u__2; //Field offset: 0x70

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 2})]
	private readonly IReadOnlyDictionary<string, object> <Header>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly ISerializable <Payload>k__BackingField; //Field offset: 0x18

	internal DataCategory DataCategory
	{
		 get { } //Length: 692
	}

	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 2})]
	public IReadOnlyDictionary<string, object> Header
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ISerializable Payload
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public EnvelopeItem(IReadOnlyDictionary<string, object> header, ISerializable payload) { }

	private MemoryStream BufferPayload(IDiagnosticLogger logger) { }

	[AsyncStateMachine(typeof(<BufferPayloadAsync>d__30))]
	private Task<MemoryStream> BufferPayloadAsync(IDiagnosticLogger logger, CancellationToken cancellationToken) { }

	[AsyncStateMachine(typeof(<DeserializeAsync>d__52))]
	public static Task<EnvelopeItem> DeserializeAsync(Stream stream, CancellationToken cancellationToken = null) { }

	[AsyncStateMachine(typeof(<DeserializeHeaderAsync>d__50))]
	private static Task<Dictionary<string, object>> DeserializeHeaderAsync(Stream stream, CancellationToken cancellationToken = null) { }

	[AsyncStateMachine(typeof(<DeserializePayloadAsync>d__51))]
	private static Task<ISerializable> DeserializePayloadAsync(Stream stream, IReadOnlyDictionary<string, object> header, CancellationToken cancellationToken = null) { }

	public void Dispose() { }

	internal static EnvelopeItem FromAttachment(SentryAttachment attachment, Stream stream) { }

	public static EnvelopeItem FromAttachment(SentryAttachment attachment) { }

	public static EnvelopeItem FromCheckIn(SentryCheckIn checkIn) { }

	internal static EnvelopeItem FromClientReport(ClientReport report) { }

	public static EnvelopeItem FromEvent(SentryEvent event) { }

	public static EnvelopeItem FromFeedback(SentryEvent event) { }

	internal static EnvelopeItem FromLog(StructuredLog log) { }

	internal static EnvelopeItem FromMetric(TraceMetric metric) { }

	internal static EnvelopeItem FromProfileInfo(ISerializable source) { }

	public static EnvelopeItem FromSession(SessionUpdate sessionUpdate) { }

	public static EnvelopeItem FromTransaction(SentryTransaction transaction) { }

	internal DataCategory get_DataCategory() { }

	[CompilerGenerated]
	public IReadOnlyDictionary<string, object> get_Header() { }

	[CompilerGenerated]
	public ISerializable get_Payload() { }

	public void Serialize(Stream stream, IDiagnosticLogger logger) { }

	[AsyncStateMachine(typeof(<SerializeAsync>d__34))]
	public Task SerializeAsync(Stream stream, IDiagnosticLogger logger, CancellationToken cancellationToken = null) { }

	private static void SerializeHeader(Stream stream, IReadOnlyDictionary<string, object> header, IDiagnosticLogger logger) { }

	[AsyncStateMachine(typeof(<SerializeHeaderAsync>d__32))]
	private static Task SerializeHeaderAsync(Stream stream, IReadOnlyDictionary<string, object> header, IDiagnosticLogger logger, CancellationToken cancellationToken) { }

	[NullableContext(2)]
	public string TryGetFileName() { }

	public Nullable<long> TryGetLength() { }

	internal Nullable<long> TryGetOrRecalculateLength() { }

	[NullableContext(2)]
	public string TryGetType() { }

}
