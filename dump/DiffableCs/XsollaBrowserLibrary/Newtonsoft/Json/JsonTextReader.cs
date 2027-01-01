namespace Newtonsoft.Json;

[Nullable(0)]
[NullableContext(1)]
internal class JsonTextReader : JsonReader, IJsonLineInfo
{
	private readonly bool _safeAsync; //Field offset: 0x78
	private readonly TextReader _reader; //Field offset: 0x80
	[Nullable(2)]
	private char[] _chars; //Field offset: 0x88
	private int _charsUsed; //Field offset: 0x90
	private int _charPos; //Field offset: 0x94
	private int _lineStartPos; //Field offset: 0x98
	private int _lineNumber; //Field offset: 0x9C
	private bool _isEndOfFile; //Field offset: 0xA0
	private StringBuffer _stringBuffer; //Field offset: 0xA8
	private StringReference _stringReference; //Field offset: 0xB8
	[Nullable(2)]
	private IArrayPool<char> _arrayPool; //Field offset: 0xC8
	[CompilerGenerated]
	[Nullable(2)]
	private JsonNameTable <PropertyNameTable>k__BackingField; //Field offset: 0xD0

	public int LineNumber
	{
		 get { } //Length: 73
	}

	public int LinePosition
	{
		 get { } //Length: 13
	}

	[Nullable(2)]
	public JsonNameTable PropertyNameTable
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
		[CompilerGenerated]
		[NullableContext(2)]
		 set { } //Length: 19
	}

	public JsonTextReader(TextReader reader) { }

	private static object BigIntegerParse(string number, CultureInfo culture) { }

	private static void BlockCopyChars(char[] src, int srcOffset, char[] dst, int dstOffset, int count) { }

	private void ClearRecentString() { }

	public override void Close() { }

	private char ConvertUnicode(bool enoughChars) { }

	private JsonReaderException CreateUnexpectedCharacterException(char c) { }

	private void EatWhitespace() { }

	private void EndComment(bool setToken, int initialPosition, int endPosition) { }

	private void EnsureBuffer() { }

	private void EnsureBufferNotEmpty() { }

	private bool EnsureChars(int relativePosition, bool append) { }

	[NullableContext(2)]
	private object FinishReadQuotedNumber(ReadType readType) { }

	[NullableContext(2)]
	private object FinishReadQuotedStringValue(ReadType readType) { }

	private void FinishReadStringIntoBuffer(int charPos, int initialPosition, int lastWritePosition) { }

	public int get_LineNumber() { }

	public int get_LinePosition() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public JsonNameTable get_PropertyNameTable() { }

	private void HandleNull() { }

	public bool HasLineInfo() { }

	private bool IsSeparator(char c) { }

	private bool MatchValue(string value) { }

	private bool MatchValue(bool enoughChars, string value) { }

	private bool MatchValueWithTrailingSeparator(string value) { }

	private void OnNewLine(int pos) { }

	private void ParseComment(bool setToken) { }

	private void ParseConstructor() { }

	private void ParseFalse() { }

	private void ParseNull() { }

	private void ParseNumber(ReadType readType) { }

	private object ParseNumberNaN(ReadType readType) { }

	private object ParseNumberNaN(ReadType readType, bool matched) { }

	private object ParseNumberNegativeInfinity(ReadType readType, bool matched) { }

	private object ParseNumberNegativeInfinity(ReadType readType) { }

	private object ParseNumberPositiveInfinity(ReadType readType) { }

	private object ParseNumberPositiveInfinity(ReadType readType, bool matched) { }

	private bool ParseObject() { }

	private bool ParsePostValue(bool ignoreComments) { }

	private bool ParseProperty() { }

	private void ParseReadNumber(ReadType readType, char firstChar, int initialPosition) { }

	private void ParseReadString(char quote, ReadType readType) { }

	private void ParseString(char quote, ReadType readType) { }

	private void ParseTrue() { }

	private void ParseUndefined() { }

	private char ParseUnicode() { }

	private void ParseUnquotedProperty() { }

	private bool ParseValue() { }

	private void PrepareBufferForReadData(bool append, int charsRequired) { }

	private void ProcessCarriageReturn(bool append) { }

	private void ProcessLineFeed() { }

	private void ProcessValueComma() { }

	public override bool Read() { }

	public override Nullable<bool> ReadAsBoolean() { }

	[NullableContext(2)]
	public override byte[] ReadAsBytes() { }

	public override Nullable<DateTime> ReadAsDateTime() { }

	public override Nullable<DateTimeOffset> ReadAsDateTimeOffset() { }

	public override Nullable<decimal> ReadAsDecimal() { }

	public override Nullable<double> ReadAsDouble() { }

	public override Nullable<int> ReadAsInt32() { }

	[NullableContext(2)]
	public override string ReadAsString() { }

	private bool ReadChars(int relativePosition, bool append) { }

	private int ReadData(bool append) { }

	private int ReadData(bool append, int charsRequired) { }

	private void ReadFinished() { }

	private bool ReadNullChar() { }

	private bool ReadNumberCharIntoBuffer(char currentChar, int charPos) { }

	private void ReadNumberIntoBuffer() { }

	[NullableContext(2)]
	private object ReadNumberValue(ReadType readType) { }

	private void ReadStringIntoBuffer(char quote) { }

	[NullableContext(2)]
	private object ReadStringValue(ReadType readType) { }

	private bool ReadUnquotedPropertyReportIfDone(char currentChar, int initialPosition) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public void set_PropertyNameTable(JsonNameTable value) { }

	private void SetNewLine(bool hasNextChar) { }

	private void ShiftBufferIfNeeded() { }

	private JsonReaderException ThrowReaderError(string message, Exception ex = null) { }

	private bool ValidIdentifierChar(char value) { }

	private void WriteCharToBuffer(char writeChar, int lastWritePosition, int writeToPosition) { }

}
