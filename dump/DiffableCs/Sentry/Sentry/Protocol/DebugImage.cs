namespace Sentry.Protocol;

[Nullable(0)]
[NullableContext(2)]
public sealed class DebugImage : ISentryJsonSerializable
{
	[CompilerGenerated]
	private string <Type>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Nullable<long> <ImageAddress>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private Nullable<long> <ImageSize>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private string <DebugId>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private string <DebugChecksum>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private string <DebugFile>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private string <CodeId>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private string <CodeFile>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private Nullable<Guid> <ModuleVersionId>k__BackingField; //Field offset: 0x60

	public string CodeFile
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public string CodeId
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public string DebugChecksum
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public string DebugFile
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public string DebugId
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Nullable<long> ImageAddress
	{
		[CompilerGenerated]
		 get { } //Length: 11
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Nullable<long> ImageSize
	{
		[CompilerGenerated]
		 get { } //Length: 11
		[CompilerGenerated]
		 set { } //Length: 8
	}

	internal Nullable<Guid> ModuleVersionId
	{
		[CompilerGenerated]
		 get { } //Length: 17
		[CompilerGenerated]
		 set { } //Length: 14
	}

	public string Type
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public DebugImage() { }

	[NullableContext(1)]
	public static DebugImage FromJson(JsonElement json) { }

	[CompilerGenerated]
	public string get_CodeFile() { }

	[CompilerGenerated]
	public string get_CodeId() { }

	[CompilerGenerated]
	public string get_DebugChecksum() { }

	[CompilerGenerated]
	public string get_DebugFile() { }

	[CompilerGenerated]
	public string get_DebugId() { }

	[CompilerGenerated]
	public Nullable<long> get_ImageAddress() { }

	[CompilerGenerated]
	public Nullable<long> get_ImageSize() { }

	[CompilerGenerated]
	internal Nullable<Guid> get_ModuleVersionId() { }

	[CompilerGenerated]
	public string get_Type() { }

	[CompilerGenerated]
	public void set_CodeFile(string value) { }

	[CompilerGenerated]
	public void set_CodeId(string value) { }

	[CompilerGenerated]
	public void set_DebugChecksum(string value) { }

	[CompilerGenerated]
	public void set_DebugFile(string value) { }

	[CompilerGenerated]
	public void set_DebugId(string value) { }

	[CompilerGenerated]
	public void set_ImageAddress(Nullable<long> value) { }

	[CompilerGenerated]
	public void set_ImageSize(Nullable<long> value) { }

	[CompilerGenerated]
	internal void set_ModuleVersionId(Nullable<Guid> value) { }

	[CompilerGenerated]
	public void set_Type(string value) { }

	[NullableContext(1)]
	public void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger logger) { }

}
