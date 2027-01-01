namespace Sentry.Internal;

[Nullable(0)]
[NullableContext(1)]
internal sealed class SentryScopeManager : IInternalScopeManager, ISentryScopeManager, IDisposable
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass12_0
	{
		[Nullable(0)]
		public SentryOptions options; //Field offset: 0x10
		[Nullable(0)]
		public ISentryClient rootClient; //Field offset: 0x18

		public <>c__DisplayClass12_0() { }

		internal KeyValuePair<Scope, ISentryClient>[] <.ctor>b__0() { }

	}

	[Nullable(0)]
	private sealed class ScopeSnapshot : IDisposable
	{
		private readonly SentryOptions _options; //Field offset: 0x10
		[Nullable(new IL2CPP_TYPE_U1[] {1, 0, 1, 1})]
		private readonly KeyValuePair<Scope, ISentryClient>[] _snapshot; //Field offset: 0x18
		private readonly SentryScopeManager _scopeManager; //Field offset: 0x20

		public ScopeSnapshot(SentryOptions options, KeyValuePair<Scope, ISentryClient>[] snapshot, SentryScopeManager scopeManager) { }

		public void Dispose() { }

	}

	[CompilerGenerated]
	private readonly IScopeStackContainer <ScopeStackContainer>k__BackingField; //Field offset: 0x10
	private readonly SentryOptions _options; //Field offset: 0x18
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 0, 1, 1})]
	private readonly Func<KeyValuePair<Scope, ISentryClient>[]> <NewStack>k__BackingField; //Field offset: 0x20

	private bool IsGlobalMode
	{
		 get { } //Length: 117
	}

	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 0, 1, 1})]
	private Func<KeyValuePair<Scope, ISentryClient>[]> NewStack
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[Nullable(new IL2CPP_TYPE_U1[] {1, 0, 1, 1})]
	private KeyValuePair<Scope, ISentryClient>[] ScopeAndClientStack
	{
		 get { } //Length: 250
		 set { } //Length: 88
	}

	public IScopeStackContainer ScopeStackContainer
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public SentryScopeManager(SentryOptions options, ISentryClient rootClient) { }

	[NullableContext(2)]
	public void BindClient(ISentryClient client) { }

	public void ConfigureScope(Action<Scope, TArg> configureScope, TArg arg) { }

	public void ConfigureScope(Action<Scope> configureScope) { }

	public Task ConfigureScopeAsync(Func<Scope, TArg, Task> configureScope, TArg arg) { }

	public Task ConfigureScopeAsync(Func<Scope, Task> configureScope) { }

	public void Dispose() { }

	private bool get_IsGlobalMode() { }

	[CompilerGenerated]
	private Func<KeyValuePair<Scope, ISentryClient>[]> get_NewStack() { }

	private KeyValuePair<Scope, ISentryClient>[] get_ScopeAndClientStack() { }

	[CompilerGenerated]
	public IScopeStackContainer get_ScopeStackContainer() { }

	public KeyValuePair<Scope, ISentryClient> GetCurrent() { }

	public IDisposable PushScope() { }

	[NullableContext(2)]
	public IDisposable PushScope(TState state) { }

	private void set_ScopeAndClientStack(KeyValuePair<Scope, ISentryClient>[] value) { }

	public void SetTag(string key, string value) { }

	public void UnsetTag(string key) { }

}
