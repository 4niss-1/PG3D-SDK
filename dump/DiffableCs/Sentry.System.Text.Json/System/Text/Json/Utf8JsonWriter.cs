namespace System.Text.Json;

[DebuggerDisplay("{DebuggerDisplay,nq}")]
internal sealed class Utf8JsonWriter : IDisposable, IAsyncDisposable
{
	[CompilerGenerated]
	private struct <DisposeAsync>d__42 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncValueTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public Utf8JsonWriter <>4__this; //Field offset: 0x28
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x30

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <FlushAsync>d__43 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public Utf8JsonWriter <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x30

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private static readonly int s_newLineLength; //Field offset: 0x0
	private static readonly char[] s_singleLineCommentDelimiter; //Field offset: 0x8
	private IBufferWriter<byte> _output; //Field offset: 0x10
	private Stream _stream; //Field offset: 0x18
	private ArrayBufferWriter<byte> _arrayBufferWriter; //Field offset: 0x20
	private Memory<byte> _memory; //Field offset: 0x28
	private bool _inObject; //Field offset: 0x38
	private bool _commentAfterNoneOrPropertyName; //Field offset: 0x39
	private JsonTokenType _tokenType; //Field offset: 0x3A
	private BitStack _bitStack; //Field offset: 0x40
	private int _currentDepth; //Field offset: 0x58
	private JsonWriterOptions _options; //Field offset: 0x60
	[CompilerGenerated]
	private int <BytesPending>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private long <BytesCommitted>k__BackingField; //Field offset: 0x78

	public long BytesCommitted
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public int BytesPending
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public int CurrentDepth
	{
		 get { } //Length: 8
	}

	private int Indentation
	{
		 get { } //Length: 6
	}

	internal JsonTokenType TokenType
	{
		 get { } //Length: 5
	}

	private static Utf8JsonWriter() { }

	private Utf8JsonWriter() { }

	[NullableContext(1)]
	public Utf8JsonWriter(IBufferWriter<byte> bufferWriter, JsonWriterOptions options = null) { }

	[NullableContext(1)]
	public Utf8JsonWriter(Stream utf8Json, JsonWriterOptions options = null) { }

	private void Base64EncodeAndWrite(ReadOnlySpan<byte> bytes, Span<byte> output, int encodingLength) { }

	private void CheckNotDisposed() { }

	internal static Utf8JsonWriter CreateEmptyInstanceForCaching() { }

	public void Dispose() { }

	[AsyncStateMachine(typeof(<DisposeAsync>d__42))]
	public ValueTask DisposeAsync() { }

	private void FirstCallToGetMemory(int requiredSize) { }

	public void Flush() { }

	[AsyncStateMachine(typeof(<FlushAsync>d__43))]
	[NullableContext(1)]
	public Task FlushAsync(CancellationToken cancellationToken = null) { }

	[CompilerGenerated]
	public long get_BytesCommitted() { }

	[CompilerGenerated]
	public int get_BytesPending() { }

	public int get_CurrentDepth() { }

	private int get_Indentation() { }

	internal JsonTokenType get_TokenType() { }

	private void Grow(int requiredSize) { }

	internal void Reset(IBufferWriter<byte> bufferWriter, JsonWriterOptions options) { }

	internal void ResetAllStateForCacheReuse() { }

	private void ResetHelper() { }

	[CompilerGenerated]
	private void set_BytesCommitted(long value) { }

	[CompilerGenerated]
	private void set_BytesPending(int value) { }

	private void SetFlagToAddListSeparatorBeforeNextItem() { }

	private void TranscodeAndWrite(ReadOnlySpan<char> escapedPropertyName, Span<byte> output) { }

	private static bool TryFormatDouble(double value, Span<byte> destination, out int bytesWritten) { }

	private static bool TryFormatSingle(float value, Span<byte> destination, out int bytesWritten) { }

	private void UpdateBitStackOnStart(byte token) { }

	private void ValidateEnd(byte token) { }

	private void ValidatePropertyNameAndDepth(ReadOnlySpan<char> propertyName) { }

	private void ValidateStart() { }

	private void ValidateWritingProperty() { }

	private void ValidateWritingProperty(byte token) { }

	private void ValidateWritingValue() { }

	private void WriteBase64ByOptions(ReadOnlySpan<byte> bytes) { }

	private void WriteBase64Indented(ReadOnlySpan<byte> bytes) { }

	private void WriteBase64Minimized(ReadOnlySpan<byte> bytes) { }

	public void WriteBase64StringValue(ReadOnlySpan<byte> bytes) { }

	[NullableContext(1)]
	public void WriteBoolean(string propertyName, bool value) { }

	public void WriteBoolean(ReadOnlySpan<char> propertyName, bool value) { }

	public void WriteBooleanValue(bool value) { }

	private void WriteEnd(byte token) { }

	public void WriteEndArray() { }

	private void WriteEndIndented(byte token) { }

	private void WriteEndMinimized(byte token) { }

	public void WriteEndObject() { }

	private void WriteEndSlow(byte token) { }

	internal void WriteFloatingPointConstant(float value) { }

	internal void WriteFloatingPointConstant(double value) { }

	private void WriteLiteralByOptions(ReadOnlySpan<byte> utf8PropertyName, ReadOnlySpan<byte> value) { }

	private void WriteLiteralByOptions(ReadOnlySpan<char> propertyName, ReadOnlySpan<byte> value) { }

	private void WriteLiteralByOptions(ReadOnlySpan<byte> utf8Value) { }

	private void WriteLiteralEscape(ReadOnlySpan<char> propertyName, ReadOnlySpan<byte> value) { }

	private void WriteLiteralEscapeProperty(ReadOnlySpan<char> propertyName, ReadOnlySpan<byte> value, int firstEscapeIndexProp) { }

	private void WriteLiteralHelper(ReadOnlySpan<byte> utf8PropertyName, ReadOnlySpan<byte> value) { }

	private void WriteLiteralIndented(ReadOnlySpan<byte> escapedPropertyName, ReadOnlySpan<byte> value) { }

	private void WriteLiteralIndented(ReadOnlySpan<char> escapedPropertyName, ReadOnlySpan<byte> value) { }

	private void WriteLiteralIndented(ReadOnlySpan<byte> utf8Value) { }

	private void WriteLiteralMinimized(ReadOnlySpan<byte> escapedPropertyName, ReadOnlySpan<byte> value) { }

	private void WriteLiteralMinimized(ReadOnlySpan<byte> utf8Value) { }

	private void WriteLiteralMinimized(ReadOnlySpan<char> escapedPropertyName, ReadOnlySpan<byte> value) { }

	private void WriteLiteralSection(ReadOnlySpan<byte> escapedPropertyNameSection, ReadOnlySpan<byte> value) { }

	private void WriteNewLine(Span<byte> output) { }

	public void WriteNull(ReadOnlySpan<char> propertyName) { }

	[NullableContext(1)]
	public void WriteNull(string propertyName) { }

	public void WriteNull(JsonEncodedText propertyName) { }

	internal void WriteNullSection(ReadOnlySpan<byte> escapedPropertyNameSection) { }

	public void WriteNullValue() { }

	public void WriteNumber(JsonEncodedText propertyName, long value) { }

	[NullableContext(1)]
	public void WriteNumber(string propertyName, long value) { }

	public void WriteNumber(ReadOnlySpan<char> propertyName, long value) { }

	public void WriteNumber(JsonEncodedText propertyName, int value) { }

	[NullableContext(1)]
	public void WriteNumber(string propertyName, int value) { }

	[NullableContext(1)]
	public void WriteNumber(string propertyName, double value) { }

	[CLSCompliant(False)]
	public void WriteNumber(ReadOnlySpan<char> propertyName, ulong value) { }

	[CLSCompliant(False)]
	[NullableContext(1)]
	public void WriteNumber(string propertyName, uint value) { }

	[NullableContext(1)]
	public void WriteNumber(string propertyName, float value) { }

	public void WriteNumber(ReadOnlySpan<char> propertyName, double value) { }

	public void WriteNumber(ReadOnlySpan<char> propertyName, float value) { }

	[CLSCompliant(False)]
	[NullableContext(1)]
	public void WriteNumber(string propertyName, ulong value) { }

	private void WriteNumberByOptions(ReadOnlySpan<char> propertyName, float value) { }

	private void WriteNumberByOptions(ReadOnlySpan<char> propertyName, ulong value) { }

	private void WriteNumberByOptions(ReadOnlySpan<char> propertyName, long value) { }

	private void WriteNumberByOptions(ReadOnlySpan<char> propertyName, double value) { }

	private void WriteNumberByOptions(ReadOnlySpan<byte> utf8PropertyName, long value) { }

	private void WriteNumberEscape(ReadOnlySpan<char> propertyName, float value) { }

	private void WriteNumberEscape(ReadOnlySpan<char> propertyName, long value) { }

	private void WriteNumberEscape(ReadOnlySpan<char> propertyName, ulong value) { }

	private void WriteNumberEscape(ReadOnlySpan<char> propertyName, double value) { }

	private void WriteNumberEscapeProperty(ReadOnlySpan<char> propertyName, ulong value, int firstEscapeIndexProp) { }

	private void WriteNumberEscapeProperty(ReadOnlySpan<char> propertyName, long value, int firstEscapeIndexProp) { }

	private void WriteNumberEscapeProperty(ReadOnlySpan<char> propertyName, double value, int firstEscapeIndexProp) { }

	private void WriteNumberEscapeProperty(ReadOnlySpan<char> propertyName, float value, int firstEscapeIndexProp) { }

	private void WriteNumberIndented(ReadOnlySpan<char> escapedPropertyName, double value) { }

	private void WriteNumberIndented(ReadOnlySpan<char> escapedPropertyName, float value) { }

	private void WriteNumberIndented(ReadOnlySpan<byte> escapedPropertyName, long value) { }

	private void WriteNumberIndented(ReadOnlySpan<char> escapedPropertyName, ulong value) { }

	private void WriteNumberIndented(ReadOnlySpan<char> escapedPropertyName, long value) { }

	private void WriteNumberMinimized(ReadOnlySpan<char> escapedPropertyName, double value) { }

	private void WriteNumberMinimized(ReadOnlySpan<char> escapedPropertyName, ulong value) { }

	private void WriteNumberMinimized(ReadOnlySpan<byte> escapedPropertyName, long value) { }

	private void WriteNumberMinimized(ReadOnlySpan<char> escapedPropertyName, float value) { }

	private void WriteNumberMinimized(ReadOnlySpan<char> escapedPropertyName, long value) { }

	public void WriteNumberValue(double value) { }

	public void WriteNumberValue(long value) { }

	[CLSCompliant(False)]
	public void WriteNumberValue(uint value) { }

	public void WriteNumberValue(decimal value) { }

	[CLSCompliant(False)]
	public void WriteNumberValue(ulong value) { }

	public void WriteNumberValue(int value) { }

	internal void WriteNumberValue(ReadOnlySpan<byte> utf8FormattedNumber) { }

	public void WriteNumberValue(float value) { }

	internal void WriteNumberValueAsString(decimal value) { }

	internal void WriteNumberValueAsString(long value) { }

	internal void WriteNumberValueAsString(ulong value) { }

	internal void WriteNumberValueAsString(float value) { }

	internal void WriteNumberValueAsString(double value) { }

	internal void WriteNumberValueAsStringUnescaped(ReadOnlySpan<byte> utf8Value) { }

	private void WriteNumberValueIndented(decimal value) { }

	private void WriteNumberValueIndented(long value) { }

	private void WriteNumberValueIndented(ulong value) { }

	private void WriteNumberValueIndented(ReadOnlySpan<byte> utf8Value) { }

	private void WriteNumberValueIndented(float value) { }

	private void WriteNumberValueIndented(double value) { }

	private void WriteNumberValueMinimized(ReadOnlySpan<byte> utf8Value) { }

	private void WriteNumberValueMinimized(ulong value) { }

	private void WriteNumberValueMinimized(float value) { }

	private void WriteNumberValueMinimized(long value) { }

	private void WriteNumberValueMinimized(double value) { }

	private void WriteNumberValueMinimized(decimal value) { }

	internal void WritePropertyName(uint value) { }

	internal void WritePropertyName(ulong value) { }

	internal void WritePropertyName(int value) { }

	internal void WritePropertyName(DateTimeOffset value) { }

	public void WritePropertyName(ReadOnlySpan<char> propertyName) { }

	[NullableContext(1)]
	public void WritePropertyName(string propertyName) { }

	public void WritePropertyName(ReadOnlySpan<byte> utf8PropertyName) { }

	public void WritePropertyName(JsonEncodedText propertyName) { }

	internal void WritePropertyName(bool value) { }

	internal void WritePropertyName(Guid value) { }

	internal void WritePropertyName(float value) { }

	internal void WritePropertyName(long value) { }

	internal void WritePropertyName(decimal value) { }

	internal void WritePropertyName(double value) { }

	internal void WritePropertyName(DateTime value) { }

	private void WritePropertyNameHelper(ReadOnlySpan<byte> utf8PropertyName) { }

	private void WritePropertyNameIndented(ReadOnlySpan<char> escapedPropertyName, byte token) { }

	private void WritePropertyNameMinimized(ReadOnlySpan<char> escapedPropertyName, byte token) { }

	internal void WritePropertyNameSection(ReadOnlySpan<byte> escapedPropertyNameSection) { }

	private void WritePropertyNameUnescaped(ReadOnlySpan<byte> utf8PropertyName) { }

	public void WriteRawValue(ReadOnlySpan<byte> utf8Json, bool skipInputValidation = false) { }

	private void WriteRawValueCore(ReadOnlySpan<byte> utf8Json, bool skipInputValidation) { }

	private void WriteStart(byte token) { }

	public void WriteStartArray() { }

	[NullableContext(1)]
	public void WriteStartArray(string propertyName) { }

	public void WriteStartArray(ReadOnlySpan<char> propertyName) { }

	private void WriteStartByOptions(ReadOnlySpan<char> propertyName, byte token) { }

	private void WriteStartEscape(ReadOnlySpan<char> propertyName, byte token) { }

	private void WriteStartEscapeProperty(ReadOnlySpan<char> propertyName, byte token, int firstEscapeIndexProp) { }

	private void WriteStartIndented(byte token) { }

	private void WriteStartMinimized(byte token) { }

	public void WriteStartObject(ReadOnlySpan<char> propertyName) { }

	[NullableContext(1)]
	public void WriteStartObject(string propertyName) { }

	public void WriteStartObject() { }

	private void WriteStartSlow(byte token) { }

	public void WriteString(ReadOnlySpan<char> propertyName, DateTimeOffset value) { }

	[NullableContext(1)]
	public void WriteString(string propertyName, DateTimeOffset value) { }

	[NullableContext(2)]
	public void WriteString(JsonEncodedText propertyName, string value) { }

	public void WriteString(ReadOnlySpan<char> propertyName, ReadOnlySpan<char> value) { }

	public void WriteString(JsonEncodedText propertyName, ReadOnlySpan<char> value) { }

	[NullableContext(1)]
	public void WriteString(string propertyName, string value) { }

	private void WriteStringByOptions(ReadOnlySpan<byte> utf8Value) { }

	private void WriteStringByOptions(ReadOnlySpan<char> value) { }

	private void WriteStringByOptions(ReadOnlySpan<byte> utf8PropertyName, ReadOnlySpan<char> value) { }

	private void WriteStringByOptions(ReadOnlySpan<char> propertyName, ReadOnlySpan<char> value) { }

	private void WriteStringByOptions(ReadOnlySpan<char> propertyName, DateTimeOffset value) { }

	private void WriteStringByOptionsPropertyName(ReadOnlySpan<char> propertyName) { }

	private void WriteStringByOptionsPropertyName(ReadOnlySpan<byte> utf8PropertyName) { }

	private void WriteStringEscape(ReadOnlySpan<byte> utf8Value) { }

	private void WriteStringEscape(ReadOnlySpan<char> value) { }

	private void WriteStringEscape(ReadOnlySpan<char> propertyName, DateTimeOffset value) { }

	private void WriteStringEscape(ReadOnlySpan<char> propertyName, ReadOnlySpan<char> value) { }

	private void WriteStringEscapeProperty(ReadOnlySpan<char> propertyName, int firstEscapeIndexProp) { }

	private void WriteStringEscapeProperty(ReadOnlySpan<char> propertyName, DateTimeOffset value, int firstEscapeIndexProp) { }

	private void WriteStringEscapeProperty(ReadOnlySpan<byte> utf8PropertyName, int firstEscapeIndexProp) { }

	private void WriteStringEscapePropertyOrValue(ReadOnlySpan<char> propertyName, ReadOnlySpan<char> value, int firstEscapeIndexProp, int firstEscapeIndexVal) { }

	private void WriteStringEscapeValue(ReadOnlySpan<byte> utf8Value, int firstEscapeIndexVal) { }

	private void WriteStringEscapeValue(ReadOnlySpan<char> value, int firstEscapeIndexVal) { }

	private void WriteStringEscapeValueOnly(ReadOnlySpan<byte> escapedPropertyName, ReadOnlySpan<char> value, int firstEscapeIndex) { }

	private void WriteStringHelperEscapeValue(ReadOnlySpan<byte> utf8PropertyName, ReadOnlySpan<char> value) { }

	private void WriteStringIndented(ReadOnlySpan<byte> escapedValue) { }

	private void WriteStringIndented(ReadOnlySpan<char> escapedPropertyName, ReadOnlySpan<char> escapedValue) { }

	private void WriteStringIndented(ReadOnlySpan<byte> escapedPropertyName, ReadOnlySpan<char> escapedValue) { }

	private void WriteStringIndented(ReadOnlySpan<char> escapedPropertyName, DateTimeOffset value) { }

	private void WriteStringIndented(ReadOnlySpan<char> escapedValue) { }

	private void WriteStringIndentedPropertyName(ReadOnlySpan<byte> escapedPropertyName) { }

	private void WriteStringIndentedPropertyName(ReadOnlySpan<char> escapedPropertyName) { }

	private void WriteStringMinimized(ReadOnlySpan<char> escapedValue) { }

	private void WriteStringMinimized(ReadOnlySpan<char> escapedPropertyName, DateTimeOffset value) { }

	private void WriteStringMinimized(ReadOnlySpan<byte> escapedPropertyName, ReadOnlySpan<char> escapedValue) { }

	private void WriteStringMinimized(ReadOnlySpan<byte> escapedValue) { }

	private void WriteStringMinimized(ReadOnlySpan<char> escapedPropertyName, ReadOnlySpan<char> escapedValue) { }

	private void WriteStringMinimizedPropertyName(ReadOnlySpan<char> escapedPropertyName) { }

	private void WriteStringMinimizedPropertyName(ReadOnlySpan<byte> escapedPropertyName) { }

	private void WriteStringPropertyNameSection(ReadOnlySpan<byte> escapedPropertyNameSection) { }

	public void WriteStringValue(ReadOnlySpan<char> value) { }

	[NullableContext(2)]
	public void WriteStringValue(string value) { }

	public void WriteStringValue(JsonEncodedText value) { }

	public void WriteStringValue(DateTime value) { }

	public void WriteStringValue(DateTimeOffset value) { }

	public void WriteStringValue(Guid value) { }

	public void WriteStringValue(ReadOnlySpan<byte> utf8Value) { }

	private void WriteStringValueIndented(DateTime value) { }

	private void WriteStringValueIndented(DateTimeOffset value) { }

	private void WriteStringValueIndented(Guid value) { }

	private void WriteStringValueMinimized(Guid value) { }

	private void WriteStringValueMinimized(DateTime value) { }

	private void WriteStringValueMinimized(DateTimeOffset value) { }

}
