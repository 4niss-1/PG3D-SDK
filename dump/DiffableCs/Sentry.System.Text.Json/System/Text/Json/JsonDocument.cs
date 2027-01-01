namespace System.Text.Json;

internal sealed class JsonDocument : IDisposable
{
	[CompilerGenerated]
	private struct <ParseAsyncCore>d__65 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<JsonDocument> <>t__builder; //Field offset: 0x8
		public Stream utf8Json; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		public JsonDocumentOptions options; //Field offset: 0x30
		private ConfiguredTaskAwaiter<ArraySegment<byte>> <>u__1; //Field offset: 0x38

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ReadToEndAsync>d__77 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<ArraySegment<byte>> <>t__builder; //Field offset: 0x8
		public Stream stream; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		private int <written>5__2; //Field offset: 0x30
		private byte[] <rented>5__3; //Field offset: 0x38
		private int <utf8BomLength>5__4; //Field offset: 0x40
		private ConfiguredTaskAwaiter<int> <>u__1; //Field offset: 0x48

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[IsReadOnly]
	internal struct DbRow
	{
		private readonly int _location; //Field offset: 0x0
		private readonly int _sizeOrLengthUnion; //Field offset: 0x4
		private readonly int _numberOfRowsAndTypeUnion; //Field offset: 0x8

		internal bool HasComplexChildren
		{
			 get { } //Length: 7
		}

		internal bool IsSimpleValue
		{
			 get { } //Length: 17
		}

		internal bool IsUnknownSize
		{
			 get { } //Length: 8
		}

		internal int Location
		{
			 get { } //Length: 3
		}

		internal int NumberOfRows
		{
			 get { } //Length: 9
		}

		internal int SizeOrLength
		{
			 get { } //Length: 8
		}

		internal JsonTokenType TokenType
		{
			 get { } //Length: 7
		}

		internal DbRow(JsonTokenType jsonTokenType, int location, int sizeOrLength) { }

		internal bool get_HasComplexChildren() { }

		internal bool get_IsSimpleValue() { }

		internal bool get_IsUnknownSize() { }

		internal int get_Location() { }

		internal int get_NumberOfRows() { }

		internal int get_SizeOrLength() { }

		internal JsonTokenType get_TokenType() { }

	}

	private struct MetadataDb : IDisposable
	{
		[CompilerGenerated]
		private int <Length>k__BackingField; //Field offset: 0x0
		private byte[] _data; //Field offset: 0x8
		private bool _convertToAlloc; //Field offset: 0x10
		private bool _isLocked; //Field offset: 0x11

		internal int Length
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 3
			[CompilerGenerated]
			private set { } //Length: 3
		}

		private MetadataDb(byte[] initialDb, bool isLocked, bool convertToAlloc) { }

		internal MetadataDb(byte[] completeDb) { }

		internal void Append(JsonTokenType tokenType, int startLocation, int length) { }

		internal void CompleteAllocations() { }

		internal MetadataDb CopySegment(int startIndex, int endIndex) { }

		internal static MetadataDb CreateRented(int payloadLength, bool convertToAlloc) { }

		public void Dispose() { }

		private void Enlarge() { }

		internal int FindIndexOfFirstUnsetSizeOrLength(JsonTokenType lookupType) { }

		private int FindOpenElement(JsonTokenType lookupType) { }

		internal DbRow Get(int index) { }

		[CompilerGenerated]
		[IsReadOnly]
		internal int get_Length() { }

		internal JsonTokenType GetJsonTokenType(int index) { }

		[CompilerGenerated]
		private void set_Length(int value) { }

		internal void SetHasComplexChildren(int index) { }

		internal void SetLength(int index, int length) { }

		internal void SetNumberOfRows(int index, int numberOfRows) { }

	}

	[IsReadOnly]
	private struct StackRow
	{
		internal readonly int SizeOrLength; //Field offset: 0x0
		internal readonly int NumberOfRows; //Field offset: 0x4

		internal StackRow(int sizeOrLength = 0, int numberOfRows = -1) { }

	}

	private struct StackRowStack : IDisposable
	{
		private byte[] _rentedBuffer; //Field offset: 0x0
		private int _topOfStack; //Field offset: 0x8

		public StackRowStack(int initialSize) { }

		public void Dispose() { }

		private void Enlarge() { }

		internal StackRow Pop() { }

		internal void Push(StackRow row) { }

	}

	private ReadOnlyMemory<byte> _utf8Json; //Field offset: 0x10
	private MetadataDb _parsedData; //Field offset: 0x20
	private byte[] _extraRentedArrayPoolBytes; //Field offset: 0x38
	private PooledByteBufferWriter _extraPooledByteBufferWriter; //Field offset: 0x40
	[CompilerGenerated]
	private readonly bool <IsDisposable>k__BackingField; //Field offset: 0x48

	internal bool IsDisposable
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public JsonElement RootElement
	{
		 get { } //Length: 41
	}

	private JsonDocument(ReadOnlyMemory<byte> utf8Json, MetadataDb parsedData, byte[] extraRentedArrayPoolBytes = null, PooledByteBufferWriter extraPooledByteBufferWriter = null, bool isDisposable = true) { }

	private static void CheckExpectedType(JsonTokenType expected, JsonTokenType actual) { }

	private void CheckNotDisposed() { }

	private static void ClearAndReturn(ArraySegment<byte> rented) { }

	internal JsonElement CloneElement(int index) { }

	public void Dispose() { }

	[CompilerGenerated]
	internal bool get_IsDisposable() { }

	public JsonElement get_RootElement() { }

	internal int GetArrayLength(int index) { }

	internal int GetEndIndex(int index, bool includeEndElement) { }

	internal JsonTokenType GetJsonTokenType(int index) { }

	internal string GetNameOfPropertyValue(int index) { }

	private ReadOnlyMemory<byte> GetPropertyRawValue(int valueIndex) { }

	internal string GetPropertyRawValueAsString(int valueIndex) { }

	internal ReadOnlyMemory<byte> GetRawValue(int index, bool includeQuotes) { }

	internal string GetRawValueAsString(int index) { }

	internal string GetString(int index, JsonTokenType expectedType) { }

	private static JsonDocument Parse(ReadOnlyMemory<byte> utf8Json, JsonReaderOptions readerOptions, byte[] extraRentedArrayPoolBytes = null, PooledByteBufferWriter extraPooledByteBufferWriter = null) { }

	[NullableContext(1)]
	public static JsonDocument Parse(Stream utf8Json, JsonDocumentOptions options = null) { }

	public static JsonDocument Parse(ReadOnlyMemory<byte> utf8Json, JsonDocumentOptions options = null) { }

	private static void Parse(ReadOnlySpan<byte> utf8JsonSpan, JsonReaderOptions readerOptions, ref MetadataDb database, ref StackRowStack stack) { }

	[NullableContext(1)]
	public static Task<JsonDocument> ParseAsync(Stream utf8Json, JsonDocumentOptions options = null, CancellationToken cancellationToken = null) { }

	[AsyncStateMachine(typeof(<ParseAsyncCore>d__65))]
	private static Task<JsonDocument> ParseAsyncCore(Stream utf8Json, JsonDocumentOptions options = null, CancellationToken cancellationToken = null) { }

	private static ArraySegment<byte> ReadToEnd(Stream stream) { }

	[AsyncStateMachine(typeof(<ReadToEndAsync>d__77))]
	private static Task<ArraySegment<byte>> ReadToEndAsync(Stream stream, CancellationToken cancellationToken) { }

	private bool TryGetNamedPropertyValue(int startIndex, int endIndex, ReadOnlySpan<byte> propertyName, out JsonElement value) { }

	internal bool TryGetNamedPropertyValue(int index, ReadOnlySpan<char> propertyName, out JsonElement value) { }

	internal bool TryGetValue(int index, out long value) { }

	internal bool TryGetValue(int index, out short value) { }

	internal bool TryGetValue(int index, out DateTimeOffset value) { }

	internal bool TryGetValue(int index, out float value) { }

	internal bool TryGetValue(int index, out double value) { }

	internal bool TryGetValue(int index, out int value) { }

	private ReadOnlySpan<byte> UnescapeString(in DbRow row, out ArraySegment<byte> rented) { }

	private void WriteComplexElement(int index, Utf8JsonWriter writer) { }

	internal void WriteElementTo(int index, Utf8JsonWriter writer) { }

	private void WritePropertyName(in DbRow row, Utf8JsonWriter writer) { }

	private void WriteString(in DbRow row, Utf8JsonWriter writer) { }

	[NullableContext(1)]
	public void WriteTo(Utf8JsonWriter writer) { }

}
