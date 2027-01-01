namespace Newtonsoft.Json;

[Nullable(0)]
[NullableContext(1)]
internal class JsonTextWriter : JsonWriter
{
	private readonly bool _safeAsync; //Field offset: 0x60
	private readonly TextWriter _writer; //Field offset: 0x68
	[Nullable(2)]
	private Base64Encoder _base64Encoder; //Field offset: 0x70
	private char _indentChar; //Field offset: 0x78
	private int _indentation; //Field offset: 0x7C
	private char _quoteChar; //Field offset: 0x80
	private bool _quoteName; //Field offset: 0x82
	[Nullable(2)]
	private bool[] _charEscapeFlags; //Field offset: 0x88
	[Nullable(2)]
	private char[] _writeBuffer; //Field offset: 0x90
	[Nullable(2)]
	private IArrayPool<char> _arrayPool; //Field offset: 0x98
	[Nullable(2)]
	private char[] _indentChars; //Field offset: 0xA0

	private Base64Encoder Base64Encoder
	{
		 get { } //Length: 230
	}

	public char QuoteChar
	{
		 get { } //Length: 8
	}

	public JsonTextWriter(TextWriter textWriter) { }

	public override void Close() { }

	private void CloseBufferAndWriter() { }

	private void EnsureWriteBuffer() { }

	private Base64Encoder get_Base64Encoder() { }

	public char get_QuoteChar() { }

	internal override void OnStringEscapeHandlingChanged() { }

	private int SetIndentChars() { }

	private void UpdateCharEscapeFlags() { }

	[NullableContext(2)]
	public override void WriteComment(string text) { }

	protected override void WriteEnd(JsonToken token) { }

	private void WriteEscapedString(string value, bool quote) { }

	protected override void WriteIndent() { }

	protected override void WriteIndentSpace() { }

	private void WriteIntegerValue(uint value, bool negative) { }

	private void WriteIntegerValue(long value) { }

	private void WriteIntegerValue(int value) { }

	private void WriteIntegerValue(ulong value, bool negative) { }

	public override void WriteNull() { }

	private int WriteNumberToBuffer(ulong value, bool negative) { }

	private int WriteNumberToBuffer(uint value, bool negative) { }

	public override void WritePropertyName(string name) { }

	public override void WritePropertyName(string name, bool escape) { }

	[NullableContext(2)]
	public override void WriteRaw(string json) { }

	public override void WriteStartArray() { }

	public override void WriteStartConstructor(string name) { }

	public override void WriteStartObject() { }

	public override void WriteUndefined() { }

	[NullableContext(2)]
	public override void WriteValue(Uri value) { }

	public override void WriteValue(TimeSpan value) { }

	public override void WriteValue(Guid value) { }

	public override void WriteValue(DateTimeOffset value) { }

	[NullableContext(2)]
	public override void WriteValue(byte[] value) { }

	public override void WriteValue(DateTime value) { }

	public override void WriteValue(decimal value) { }

	public override void WriteValue(byte value) { }

	[CLSCompliant(False)]
	public override void WriteValue(sbyte value) { }

	[CLSCompliant(False)]
	public override void WriteValue(ushort value) { }

	[NullableContext(2)]
	public override void WriteValue(string value) { }

	[NullableContext(2)]
	public override void WriteValue(object value) { }

	public override void WriteValue(int value) { }

	[CLSCompliant(False)]
	public override void WriteValue(uint value) { }

	public override void WriteValue(long value) { }

	public override void WriteValue(char value) { }

	public override void WriteValue(float value) { }

	public override void WriteValue(double value) { }

	public override void WriteValue(Nullable<double> value) { }

	public override void WriteValue(bool value) { }

	public override void WriteValue(short value) { }

	public override void WriteValue(Nullable<float> value) { }

	[CLSCompliant(False)]
	public override void WriteValue(ulong value) { }

	protected override void WriteValueDelimiter() { }

	private void WriteValueInternal(string value, JsonToken token) { }

	private int WriteValueToBuffer(DateTimeOffset value) { }

	private int WriteValueToBuffer(DateTime value) { }

}
