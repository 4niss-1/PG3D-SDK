namespace Sentry;

[Nullable(0)]
[NullableContext(1)]
public class BaggageHeader
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<KeyValuePair<string, string>, bool> <>9__10_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<KeyValuePair<string, string>, string> <>9__10_1; //Field offset: 0x10
		[Nullable(0)]
		public static Func<KeyValuePair<string, string>, string> <>9__10_2; //Field offset: 0x18
		[Nullable(0)]
		public static Func<IGrouping<string, string>, string> <>9__10_3; //Field offset: 0x20
		[Nullable(0)]
		public static Func<IGrouping<string, string>, string> <>9__10_4; //Field offset: 0x28
		[Nullable(0)]
		public static Func<KeyValuePair<string, string>, string> <>9__11_0; //Field offset: 0x30
		[Nullable(0)]
		public static Func<KeyValuePair<string, string>, bool> <>9__13_0; //Field offset: 0x38
		[Nullable(0)]
		public static Func<KeyValuePair<string, string>, KeyValuePair<string, string>> <>9__13_1; //Field offset: 0x40
		[Nullable(0)]
		public static Func<char, bool> <>9__15_0; //Field offset: 0x48

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <Create>b__13_0(KeyValuePair<string, string> member) { }

		[NullableContext(0)]
		internal KeyValuePair<string, string> <Create>b__13_1(KeyValuePair<string, string> kvp) { }

		[NullableContext(0)]
		internal bool <GetSentryMembers>b__10_0(KeyValuePair<string, string> kvp) { }

		[NullableContext(0)]
		internal string <GetSentryMembers>b__10_1(KeyValuePair<string, string> kvp) { }

		[NullableContext(0)]
		internal string <GetSentryMembers>b__10_2(KeyValuePair<string, string> kvp) { }

		[NullableContext(0)]
		internal string <GetSentryMembers>b__10_3(IGrouping<string, string> g) { }

		[NullableContext(0)]
		internal string <GetSentryMembers>b__10_4(IGrouping<string, string> g) { }

		internal bool <IsValidKey>b__15_0(char c) { }

		[NullableContext(0)]
		internal string <ToString>b__11_0(KeyValuePair<string, string> x) { }

	}

	[CompilerGenerated]
	[Nullable(2)]
	private static IDiagnosticLogger <Logger>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {1, 0, 1, 1})]
	private readonly IReadOnlyList<KeyValuePair<string, string>> <Members>k__BackingField; //Field offset: 0x10

	[Nullable(2)]
	internal static IDiagnosticLogger Logger
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 78
	}

	[Nullable(new IL2CPP_TYPE_U1[] {1, 0, 1, 1})]
	internal IReadOnlyList<KeyValuePair<string, string>> Members
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	private static BaggageHeader() { }

	private BaggageHeader(IEnumerable<KeyValuePair<string, string>> members) { }

	internal static BaggageHeader Create(IEnumerable<KeyValuePair<string, string>> items, bool useSentryPrefix = false) { }

	[CompilerGenerated]
	[NullableContext(2)]
	internal static IDiagnosticLogger get_Logger() { }

	[CompilerGenerated]
	internal IReadOnlyList<KeyValuePair<string, string>> get_Members() { }

	internal Dictionary<string, string> GetSentryMembers() { }

	[NullableContext(2)]
	private static bool IsValidKey(string key) { }

	public override string ToString() { }

	internal static BaggageHeader TryParse(string baggage, bool onlySentry = false) { }

}
