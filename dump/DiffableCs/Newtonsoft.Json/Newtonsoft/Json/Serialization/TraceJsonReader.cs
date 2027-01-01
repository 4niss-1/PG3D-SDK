namespace Newtonsoft.Json.Serialization;

[Nullable(0)]
[NullableContext(1)]
internal class TraceJsonReader : JsonReader, IJsonLineInfo
{
	private readonly JsonReader _innerReader; //Field offset: 0x78
	private readonly JsonTextWriter _textWriter; //Field offset: 0x80
	private readonly StringWriter _sw; //Field offset: 0x88

	public override int Depth
	{
		 get { } //Length: 42
	}

	private int Newtonsoft.Json.IJsonLineInfo.LineNumber
	{
		 get { } //Length: 89
	}

	private int Newtonsoft.Json.IJsonLineInfo.LinePosition
	{
		 get { } //Length: 89
	}

	public override string Path
	{
		 get { } //Length: 42
	}

	public override JsonToken TokenType
	{
		 get { } //Length: 42
	}

	[Nullable(2)]
	public override object Value
	{
		[NullableContext(2)]
		 get { } //Length: 42
	}

	[Nullable(2)]
	public override Type ValueType
	{
		[NullableContext(2)]
		 get { } //Length: 42
	}

	public TraceJsonReader(JsonReader innerReader) { }

	public override void Close() { }

	public override int get_Depth() { }

	public override string get_Path() { }

	public override JsonToken get_TokenType() { }

	[NullableContext(2)]
	public override object get_Value() { }

	[NullableContext(2)]
	public override Type get_ValueType() { }

	public string GetDeserializedJsonMessage() { }

	private int Newtonsoft.Json.IJsonLineInfo.get_LineNumber() { }

	private int Newtonsoft.Json.IJsonLineInfo.get_LinePosition() { }

	private bool Newtonsoft.Json.IJsonLineInfo.HasLineInfo() { }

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

	public void WriteCurrentToken() { }

}
