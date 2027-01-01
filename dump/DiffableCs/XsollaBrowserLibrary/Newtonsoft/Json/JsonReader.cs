namespace Newtonsoft.Json;

[Nullable(0)]
[NullableContext(2)]
internal abstract class JsonReader : IDisposable
{
	[NullableContext(0)]
	protected internal enum State
	{
		Start = 0,
		Complete = 1,
		Property = 2,
		ObjectStart = 3,
		Object = 4,
		ArrayStart = 5,
		Array = 6,
		Closed = 7,
		PostValue = 8,
		ConstructorStart = 9,
		Constructor = 10,
		Error = 11,
		Finished = 12,
	}

	private JsonToken _tokenType; //Field offset: 0x10
	private object _value; //Field offset: 0x18
	internal char _quoteChar; //Field offset: 0x20
	internal State _currentState; //Field offset: 0x24
	private JsonPosition _currentPosition; //Field offset: 0x28
	private CultureInfo _culture; //Field offset: 0x40
	private DateTimeZoneHandling _dateTimeZoneHandling; //Field offset: 0x48
	private Nullable<int> _maxDepth; //Field offset: 0x4C
	private bool _hasExceededMaxDepth; //Field offset: 0x54
	internal DateParseHandling _dateParseHandling; //Field offset: 0x58
	internal FloatParseHandling _floatParseHandling; //Field offset: 0x5C
	private string _dateFormatString; //Field offset: 0x60
	private List<JsonPosition> _stack; //Field offset: 0x68
	[CompilerGenerated]
	private bool <CloseInput>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private bool <SupportMultipleContent>k__BackingField; //Field offset: 0x71

	public bool CloseInput
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	[Nullable(1)]
	public CultureInfo Culture
	{
		[NullableContext(1)]
		 get { } //Length: 84
		[NullableContext(1)]
		 set { } //Length: 13
	}

	protected State CurrentState
	{
		 get { } //Length: 4
	}

	public string DateFormatString
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public DateParseHandling DateParseHandling
	{
		 get { } //Length: 4
		 set { } //Length: 99
	}

	public DateTimeZoneHandling DateTimeZoneHandling
	{
		 get { } //Length: 4
		 set { } //Length: 99
	}

	public virtual int Depth
	{
		 get { } //Length: 111
	}

	public FloatParseHandling FloatParseHandling
	{
		 get { } //Length: 4
		 set { } //Length: 99
	}

	public Nullable<int> MaxDepth
	{
		 get { } //Length: 5
		 set { } //Length: 177
	}

	[Nullable(1)]
	public virtual string Path
	{
		[NullableContext(1)]
		 get { } //Length: 252
	}

	public bool SupportMultipleContent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public virtual JsonToken TokenType
	{
		 get { } //Length: 4
	}

	public virtual object Value
	{
		 get { } //Length: 5
	}

	public virtual Type ValueType
	{
		 get { } //Length: 19
	}

	protected JsonReader() { }

	public virtual void Close() { }

	[NullableContext(1)]
	internal JsonReaderException CreateUnexpectedEndException() { }

	protected virtual void Dispose(bool disposing) { }

	[CompilerGenerated]
	public bool get_CloseInput() { }

	[NullableContext(1)]
	public CultureInfo get_Culture() { }

	protected State get_CurrentState() { }

	public string get_DateFormatString() { }

	public DateParseHandling get_DateParseHandling() { }

	public DateTimeZoneHandling get_DateTimeZoneHandling() { }

	public virtual int get_Depth() { }

	public FloatParseHandling get_FloatParseHandling() { }

	public Nullable<int> get_MaxDepth() { }

	[NullableContext(1)]
	public virtual string get_Path() { }

	[CompilerGenerated]
	public bool get_SupportMultipleContent() { }

	public virtual JsonToken get_TokenType() { }

	public virtual object get_Value() { }

	public virtual Type get_ValueType() { }

	private JsonToken GetContentToken() { }

	internal JsonPosition GetPosition(int depth) { }

	private JsonContainerType GetTypeForCloseToken(JsonToken token) { }

	internal bool MoveToContent() { }

	private JsonContainerType Peek() { }

	private JsonContainerType Pop() { }

	private void Push(JsonContainerType value) { }

	public abstract bool Read() { }

	internal void ReadAndAssert() { }

	internal bool ReadAndMoveToContent() { }

	[NullableContext(1)]
	private bool ReadArrayElementIntoByteArrayReportDone(List<byte> buffer) { }

	[NullableContext(1)]
	internal byte[] ReadArrayIntoByteArray() { }

	public virtual Nullable<bool> ReadAsBoolean() { }

	public virtual byte[] ReadAsBytes() { }

	public virtual Nullable<DateTime> ReadAsDateTime() { }

	public virtual Nullable<DateTimeOffset> ReadAsDateTimeOffset() { }

	public virtual Nullable<decimal> ReadAsDecimal() { }

	public virtual Nullable<double> ReadAsDouble() { }

	public virtual Nullable<int> ReadAsInt32() { }

	public virtual string ReadAsString() { }

	internal Nullable<bool> ReadBooleanString(string s) { }

	internal Nullable<DateTimeOffset> ReadDateTimeOffsetString(string s) { }

	internal Nullable<DateTime> ReadDateTimeString(string s) { }

	internal Nullable<decimal> ReadDecimalString(string s) { }

	internal Nullable<double> ReadDoubleString(string s) { }

	internal void ReaderReadAndAssert() { }

	internal bool ReadForType(JsonContract contract, bool hasConverter) { }

	internal void ReadForTypeAndAssert(JsonContract contract, bool hasConverter) { }

	internal Nullable<int> ReadInt32String(string s) { }

	internal void ReadIntoWrappedTypeObject() { }

	[CompilerGenerated]
	public void set_CloseInput(bool value) { }

	[NullableContext(1)]
	public void set_Culture(CultureInfo value) { }

	public void set_DateFormatString(string value) { }

	public void set_DateParseHandling(DateParseHandling value) { }

	public void set_DateTimeZoneHandling(DateTimeZoneHandling value) { }

	public void set_FloatParseHandling(FloatParseHandling value) { }

	public void set_MaxDepth(Nullable<int> value) { }

	[CompilerGenerated]
	public void set_SupportMultipleContent(bool value) { }

	private void SetFinished() { }

	internal void SetPostValueState(bool updateIndex) { }

	protected void SetStateBasedOnCurrent() { }

	protected void SetToken(JsonToken newToken) { }

	protected void SetToken(JsonToken newToken, object value, bool updateIndex) { }

	protected void SetToken(JsonToken newToken, object value) { }

	public void Skip() { }

	private void System.IDisposable.Dispose() { }

	private void UpdateScopeWithFinishedValue() { }

	private void ValidateEnd(JsonToken endToken) { }

}
