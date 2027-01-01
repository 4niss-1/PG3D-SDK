namespace System.Text.Json;

[Nullable(0)]
[NullableContext(2)]
internal class JsonException : Exception
{
	internal string _message; //Field offset: 0x90
	[CompilerGenerated]
	private bool <AppendPathInformation>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private Nullable<long> <LineNumber>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private Nullable<long> <BytePositionInLine>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private string <Path>k__BackingField; //Field offset: 0xC0

	internal bool AppendPathInformation
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public Nullable<long> BytePositionInLine
	{
		[CompilerGenerated]
		 get { } //Length: 14
		[CompilerGenerated]
		internal set { } //Length: 11
	}

	public Nullable<long> LineNumber
	{
		[CompilerGenerated]
		 get { } //Length: 14
		[CompilerGenerated]
		internal set { } //Length: 11
	}

	[Nullable(1)]
	public override string Message
	{
		[NullableContext(1)]
		 get { } //Length: 20
	}

	public string Path
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 19
	}

	public JsonException(string message, string path, Nullable<long> lineNumber, Nullable<long> bytePositionInLine) { }

	public JsonException(string message, Exception innerException) { }

	public JsonException(string message) { }

	public JsonException() { }

	[NullableContext(1)]
	protected JsonException(SerializationInfo info, StreamingContext context) { }

	[CompilerGenerated]
	internal bool get_AppendPathInformation() { }

	[CompilerGenerated]
	public Nullable<long> get_BytePositionInLine() { }

	[CompilerGenerated]
	public Nullable<long> get_LineNumber() { }

	[NullableContext(1)]
	public override string get_Message() { }

	[CompilerGenerated]
	public string get_Path() { }

	[NullableContext(1)]
	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }

	[CompilerGenerated]
	internal void set_AppendPathInformation(bool value) { }

	[CompilerGenerated]
	internal void set_BytePositionInLine(Nullable<long> value) { }

	[CompilerGenerated]
	internal void set_LineNumber(Nullable<long> value) { }

	[CompilerGenerated]
	internal void set_Path(string value) { }

	internal void SetMessage(string message) { }

}
