namespace Sentry;

[DebuggerDisplay("{Function}")]
[Nullable(0)]
[NullableContext(2)]
public sealed class SentryStackFrame : ISentryJsonSerializable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<JsonElement, string> <>9__93_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<JsonElement, string> <>9__93_1; //Field offset: 0x10
		[Nullable(0)]
		public static Func<JsonElement, int> <>9__93_2; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		[NullableContext(1)]
		internal PrefixOrPatternMatcher <.cctor>b__95_0() { }

		[NullableContext(1)]
		internal DelimitedPrefixOrPatternMatcher <.cctor>b__95_1() { }

		[NullableContext(0)]
		internal string <FromJson>b__93_0(JsonElement j) { }

		[NullableContext(0)]
		internal string <FromJson>b__93_1(JsonElement j) { }

		internal int <FromJson>b__93_2(JsonElement j) { }

	}

	[Nullable(1)]
	private static readonly Lazy<PrefixOrPatternMatcher> LazyModuleMatcher; //Field offset: 0x0
	[Nullable(1)]
	private static readonly Lazy<DelimitedPrefixOrPatternMatcher> LazyFunctionMatcher; //Field offset: 0x8
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private List<string> <InternalPreContext>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private List<string> <InternalPostContext>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	private Dictionary<string, string> <InternalVars>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private List<int> <InternalFramesOmitted>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private bool <IsCodeLocation>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private string <FileName>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private string <Function>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private string <Module>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private Nullable<int> <LineNumber>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private Nullable<int> <ColumnNumber>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private string <AbsolutePath>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private string <ContextLine>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private Nullable<bool> <InApp>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private string <Package>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private string <Platform>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private Nullable<long> <ImageAddress>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private Nullable<long> <SymbolAddress>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private Nullable<long> <InstructionAddress>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private string <AddressMode>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	private Nullable<long> <FunctionId>k__BackingField; //Field offset: 0xC0

	public string AbsolutePath
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public string AddressMode
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public Nullable<int> ColumnNumber
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public string ContextLine
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public string FileName
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public string Function
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Nullable<long> FunctionId
	{
		[CompilerGenerated]
		 get { } //Length: 14
		[CompilerGenerated]
		 set { } //Length: 11
	}

	public Nullable<long> ImageAddress
	{
		[CompilerGenerated]
		 get { } //Length: 14
		[CompilerGenerated]
		 set { } //Length: 11
	}

	public Nullable<bool> InApp
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public Nullable<long> InstructionAddress
	{
		[CompilerGenerated]
		 get { } //Length: 14
		[CompilerGenerated]
		 set { } //Length: 11
	}

	internal List<int> InternalFramesOmitted
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	internal List<string> InternalPostContext
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	internal List<string> InternalPreContext
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	internal Dictionary<string, string> InternalVars
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	internal bool IsCodeLocation
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Nullable<int> LineNumber
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public string Module
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public string Package
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public string Platform
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 16
	}

	public Nullable<long> SymbolAddress
	{
		[CompilerGenerated]
		 get { } //Length: 14
		[CompilerGenerated]
		 set { } //Length: 1079
	}

	private static SentryStackFrame() { }

	public SentryStackFrame() { }

	[NullableContext(1)]
	private void ConfigureAppFrame(SentryOptions options, string parameter, IStringOrRegexMatcher matcher) { }

	[NullableContext(1)]
	public void ConfigureAppFrame(SentryOptions options) { }

	[NullableContext(1)]
	public static SentryStackFrame FromJson(JsonElement json) { }

	[CompilerGenerated]
	public string get_AbsolutePath() { }

	[CompilerGenerated]
	public string get_AddressMode() { }

	[CompilerGenerated]
	public Nullable<int> get_ColumnNumber() { }

	[CompilerGenerated]
	public string get_ContextLine() { }

	[CompilerGenerated]
	public string get_FileName() { }

	[CompilerGenerated]
	public string get_Function() { }

	[CompilerGenerated]
	public Nullable<long> get_FunctionId() { }

	[CompilerGenerated]
	public Nullable<long> get_ImageAddress() { }

	[CompilerGenerated]
	public Nullable<bool> get_InApp() { }

	[CompilerGenerated]
	public Nullable<long> get_InstructionAddress() { }

	[CompilerGenerated]
	internal List<int> get_InternalFramesOmitted() { }

	[CompilerGenerated]
	internal List<string> get_InternalPostContext() { }

	[CompilerGenerated]
	internal List<string> get_InternalPreContext() { }

	[CompilerGenerated]
	internal Dictionary<string, string> get_InternalVars() { }

	[CompilerGenerated]
	internal bool get_IsCodeLocation() { }

	[CompilerGenerated]
	public Nullable<int> get_LineNumber() { }

	[CompilerGenerated]
	public string get_Module() { }

	[CompilerGenerated]
	public string get_Package() { }

	[CompilerGenerated]
	public string get_Platform() { }

	[CompilerGenerated]
	public Nullable<long> get_SymbolAddress() { }

	[CompilerGenerated]
	public void set_AbsolutePath(string value) { }

	[CompilerGenerated]
	public void set_AddressMode(string value) { }

	[CompilerGenerated]
	public void set_ColumnNumber(Nullable<int> value) { }

	[CompilerGenerated]
	public void set_ContextLine(string value) { }

	[CompilerGenerated]
	public void set_FileName(string value) { }

	[CompilerGenerated]
	public void set_Function(string value) { }

	[CompilerGenerated]
	public void set_FunctionId(Nullable<long> value) { }

	[CompilerGenerated]
	public void set_ImageAddress(Nullable<long> value) { }

	[CompilerGenerated]
	public void set_InApp(Nullable<bool> value) { }

	[CompilerGenerated]
	public void set_InstructionAddress(Nullable<long> value) { }

	[CompilerGenerated]
	private void set_InternalFramesOmitted(List<int> value) { }

	[CompilerGenerated]
	private void set_InternalPostContext(List<string> value) { }

	[CompilerGenerated]
	private void set_InternalPreContext(List<string> value) { }

	[CompilerGenerated]
	private void set_InternalVars(Dictionary<string, string> value) { }

	[CompilerGenerated]
	public void set_LineNumber(Nullable<int> value) { }

	[CompilerGenerated]
	public void set_Module(string value) { }

	[CompilerGenerated]
	public void set_Package(string value) { }

	[CompilerGenerated]
	public void set_Platform(string value) { }

	[CompilerGenerated]
	public void set_SymbolAddress(Nullable<long> value) { }

	[NullableContext(1)]
	public void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger logger) { }

}
