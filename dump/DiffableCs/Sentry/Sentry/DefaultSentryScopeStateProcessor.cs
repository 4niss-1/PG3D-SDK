namespace Sentry;

public class DefaultSentryScopeStateProcessor : ISentryScopeStateProcessor
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<KeyValuePair<string, string>, bool> <>9__1_0; //Field offset: 0x8
		public static Func<KeyValuePair<string, object>, bool> <>9__1_1; //Field offset: 0x10
		public static Func<KeyValuePair<string, object>, KeyValuePair<string, string>> <>9__1_2; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal bool <Apply>b__1_0(KeyValuePair<string, string> kv) { }

		internal bool <Apply>b__1_1(KeyValuePair<string, object> kv) { }

		internal KeyValuePair<string, string> <Apply>b__1_2(KeyValuePair<string, object> k) { }

	}

	[Nullable(1)]
	private static readonly char[] TrimFilter; //Field offset: 0x0

	private static DefaultSentryScopeStateProcessor() { }

	public DefaultSentryScopeStateProcessor() { }

	[NullableContext(1)]
	public void Apply(Scope scope, object state) { }

}
