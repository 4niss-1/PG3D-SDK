namespace Newtonsoft.Json;

[Nullable(0)]
[NullableContext(1)]
internal abstract class JsonWriter : IDisposable
{
	[NullableContext(0)]
	internal enum State
	{
		Start = 0,
		Property = 1,
		ObjectStart = 2,
		Object = 3,
		ArrayStart = 4,
		Array = 5,
		ConstructorStart = 6,
		Constructor = 7,
		Closed = 8,
		Error = 9,
	}

	private static readonly State[][] StateArray; //Field offset: 0x0
	internal static readonly State[][] StateArrayTemplate; //Field offset: 0x8
	[Nullable(2)]
	private List<JsonPosition> _stack; //Field offset: 0x10
	private JsonPosition _currentPosition; //Field offset: 0x18
	private State _currentState; //Field offset: 0x30
	private Formatting _formatting; //Field offset: 0x34
	[CompilerGenerated]
	private bool <CloseOutput>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private bool <AutoCompleteOnClose>k__BackingField; //Field offset: 0x39
	private DateFormatHandling _dateFormatHandling; //Field offset: 0x3C
	private DateTimeZoneHandling _dateTimeZoneHandling; //Field offset: 0x40
	private StringEscapeHandling _stringEscapeHandling; //Field offset: 0x44
	private FloatFormatHandling _floatFormatHandling; //Field offset: 0x48
	[Nullable(2)]
	private string _dateFormatString; //Field offset: 0x50
	[Nullable(2)]
	private CultureInfo _culture; //Field offset: 0x58

	public bool AutoCompleteOnClose
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool CloseOutput
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	internal string ContainerPath
	{
		 get { } //Length: 136
	}

	public CultureInfo Culture
	{
		 get { } //Length: 84
		 set { } //Length: 13
	}

	public DateFormatHandling DateFormatHandling
	{
		 get { } //Length: 4
		 set { } //Length: 99
	}

	[Nullable(2)]
	public string DateFormatString
	{
		[NullableContext(2)]
		 get { } //Length: 5
		[NullableContext(2)]
		 set { } //Length: 13
	}

	public DateTimeZoneHandling DateTimeZoneHandling
	{
		 get { } //Length: 4
		 set { } //Length: 99
	}

	public FloatFormatHandling FloatFormatHandling
	{
		 get { } //Length: 4
		 set { } //Length: 99
	}

	public Formatting Formatting
	{
		 get { } //Length: 4
		 set { } //Length: 99
	}

	public string Path
	{
		 get { } //Length: 252
	}

	public StringEscapeHandling StringEscapeHandling
	{
		 get { } //Length: 4
		 set { } //Length: 118
	}

	protected internal int Top
	{
		 get { } //Length: 81
	}

	public WriteState WriteState
	{
		 get { } //Length: 28
	}

	private static JsonWriter() { }

	protected JsonWriter() { }

	internal void AutoComplete(JsonToken tokenBeingWritten) { }

	private void AutoCompleteAll() { }

	private void AutoCompleteClose(JsonContainerType type) { }

	internal static State[][] BuildStateArray() { }

	private int CalculateLevelsToComplete(JsonContainerType type) { }

	private int CalculateWriteTokenFinalDepth(JsonReader reader) { }

	private int CalculateWriteTokenInitialDepth(JsonReader reader) { }

	public virtual void Close() { }

	private static JsonWriterException CreateUnsupportedTypeException(JsonWriter writer, object value) { }

	protected virtual void Dispose(bool disposing) { }

	[CompilerGenerated]
	public bool get_AutoCompleteOnClose() { }

	[CompilerGenerated]
	public bool get_CloseOutput() { }

	internal string get_ContainerPath() { }

	public CultureInfo get_Culture() { }

	public DateFormatHandling get_DateFormatHandling() { }

	[NullableContext(2)]
	public string get_DateFormatString() { }

	public DateTimeZoneHandling get_DateTimeZoneHandling() { }

	public FloatFormatHandling get_FloatFormatHandling() { }

	public Formatting get_Formatting() { }

	public string get_Path() { }

	public StringEscapeHandling get_StringEscapeHandling() { }

	protected internal int get_Top() { }

	public WriteState get_WriteState() { }

	private JsonToken GetCloseTokenForType(JsonContainerType type) { }

	internal void InternalWriteComment() { }

	internal void InternalWriteEnd(JsonContainerType container) { }

	internal void InternalWritePropertyName(string name) { }

	internal void InternalWriteRaw() { }

	internal void InternalWriteStart(JsonToken token, JsonContainerType container) { }

	internal void InternalWriteValue(JsonToken token) { }

	private bool IsWriteTokenIncomplete(JsonReader reader, bool writeChildren, int initialDepth) { }

	internal virtual void OnStringEscapeHandlingChanged() { }

	private JsonContainerType Peek() { }

	private JsonContainerType Pop() { }

	private void Push(JsonContainerType value) { }

	private static void ResolveConvertibleValue(IConvertible convertible, out PrimitiveTypeCode typeCode, out object value) { }

	[CompilerGenerated]
	public void set_AutoCompleteOnClose(bool value) { }

	[CompilerGenerated]
	public void set_CloseOutput(bool value) { }

	public void set_Culture(CultureInfo value) { }

	public void set_DateFormatHandling(DateFormatHandling value) { }

	[NullableContext(2)]
	public void set_DateFormatString(string value) { }

	public void set_DateTimeZoneHandling(DateTimeZoneHandling value) { }

	public void set_FloatFormatHandling(FloatFormatHandling value) { }

	public void set_Formatting(Formatting value) { }

	public void set_StringEscapeHandling(StringEscapeHandling value) { }

	protected void SetWriteState(JsonToken token, object value) { }

	private void System.IDisposable.Dispose() { }

	private void UpdateCurrentState() { }

	internal void UpdateScopeWithFinishedValue() { }

	[NullableContext(2)]
	public virtual void WriteComment(string text) { }

	private void WriteConstructorDate(JsonReader reader) { }

	public virtual void WriteEnd() { }

	private void WriteEnd(JsonContainerType type) { }

	protected virtual void WriteEnd(JsonToken token) { }

	public virtual void WriteEndArray() { }

	public virtual void WriteEndConstructor() { }

	public virtual void WriteEndObject() { }

	protected virtual void WriteIndent() { }

	protected virtual void WriteIndentSpace() { }

	public virtual void WriteNull() { }

	public virtual void WritePropertyName(string name) { }

	public virtual void WritePropertyName(string name, bool escape) { }

	[NullableContext(2)]
	public virtual void WriteRaw(string json) { }

	[NullableContext(2)]
	public virtual void WriteRawValue(string json) { }

	public virtual void WriteStartArray() { }

	public virtual void WriteStartConstructor(string name) { }

	public virtual void WriteStartObject() { }

	public void WriteToken(JsonReader reader, bool writeChildren) { }

	[NullableContext(2)]
	public void WriteToken(JsonToken token, object value) { }

	internal virtual void WriteToken(JsonReader reader, bool writeChildren, bool writeDateConstructorAsDate, bool writeComments) { }

	public void WriteToken(JsonReader reader) { }

	public virtual void WriteUndefined() { }

	public virtual void WriteValue(Nullable<char> value) { }

	public virtual void WriteValue(Nullable<byte> value) { }

	[CLSCompliant(False)]
	public virtual void WriteValue(Nullable<sbyte> value) { }

	public virtual void WriteValue(Nullable<decimal> value) { }

	public virtual void WriteValue(Nullable<DateTime> value) { }

	public virtual void WriteValue(Nullable<DateTimeOffset> value) { }

	public virtual void WriteValue(Nullable<TimeSpan> value) { }

	[NullableContext(2)]
	public virtual void WriteValue(byte[] value) { }

	[NullableContext(2)]
	public virtual void WriteValue(Uri value) { }

	[NullableContext(2)]
	public virtual void WriteValue(object value) { }

	[CLSCompliant(False)]
	public virtual void WriteValue(Nullable<ushort> value) { }

	internal static void WriteValue(JsonWriter writer, PrimitiveTypeCode typeCode, object value) { }

	public virtual void WriteValue(Nullable<Guid> value) { }

	public virtual void WriteValue(Nullable<short> value) { }

	public virtual void WriteValue(bool value) { }

	public virtual void WriteValue(Nullable<double> value) { }

	[NullableContext(2)]
	public virtual void WriteValue(string value) { }

	public virtual void WriteValue(int value) { }

	[CLSCompliant(False)]
	public virtual void WriteValue(uint value) { }

	public virtual void WriteValue(long value) { }

	[CLSCompliant(False)]
	public virtual void WriteValue(ulong value) { }

	public virtual void WriteValue(float value) { }

	public virtual void WriteValue(double value) { }

	public virtual void WriteValue(short value) { }

	[CLSCompliant(False)]
	public virtual void WriteValue(ushort value) { }

	public virtual void WriteValue(char value) { }

	public virtual void WriteValue(Nullable<bool> value) { }

	public virtual void WriteValue(byte value) { }

	public virtual void WriteValue(decimal value) { }

	public virtual void WriteValue(DateTime value) { }

	public virtual void WriteValue(DateTimeOffset value) { }

	public virtual void WriteValue(Guid value) { }

	public virtual void WriteValue(TimeSpan value) { }

	public virtual void WriteValue(Nullable<int> value) { }

	[CLSCompliant(False)]
	public virtual void WriteValue(Nullable<uint> value) { }

	public virtual void WriteValue(Nullable<long> value) { }

	[CLSCompliant(False)]
	public virtual void WriteValue(Nullable<ulong> value) { }

	public virtual void WriteValue(Nullable<float> value) { }

	[CLSCompliant(False)]
	public virtual void WriteValue(sbyte value) { }

	protected virtual void WriteValueDelimiter() { }

}
