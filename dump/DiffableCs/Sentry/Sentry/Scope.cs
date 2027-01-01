namespace Sentry;

[Nullable(0)]
[NullableContext(1)]
public class Scope : IEventLike, IHasTags, IHasExtra
{
	[CompilerGenerated]
	private sealed class <GetAllEventProcessors>d__115 : IEnumerable<ISentryEventProcessor>, IEnumerable, IEnumerator<ISentryEventProcessor>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private ISentryEventProcessor <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		[Nullable(0)]
		public Scope <>4__this; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private IEnumerator<ISentryEventProcessor> <>7__wrap1; //Field offset: 0x30

		private ISentryEventProcessor System.Collections.Generic.IEnumerator<Sentry.Extensibility.ISentryEventProcessor>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 5
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 5
		}

		[DebuggerHidden]
		public <GetAllEventProcessors>d__115(int <>1__state) { }

		private void <>m__Finally1() { }

		private void <>m__Finally2() { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<ISentryEventProcessor> System.Collections.Generic.IEnumerable<Sentry.Extensibility.ISentryEventProcessor>.GetEnumerator() { }

		[DebuggerHidden]
		private ISentryEventProcessor System.Collections.Generic.IEnumerator<Sentry.Extensibility.ISentryEventProcessor>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <GetAllExceptionProcessors>d__117 : IEnumerable<ISentryEventExceptionProcessor>, IEnumerable, IEnumerator<ISentryEventExceptionProcessor>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private ISentryEventExceptionProcessor <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		[Nullable(0)]
		public Scope <>4__this; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private IEnumerator<ISentryEventExceptionProcessor> <>7__wrap1; //Field offset: 0x30

		private ISentryEventExceptionProcessor System.Collections.Generic.IEnumerator<Sentry.Extensibility.ISentryEventExceptionProcessor>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 5
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 5
		}

		[DebuggerHidden]
		public <GetAllExceptionProcessors>d__117(int <>1__state) { }

		private void <>m__Finally1() { }

		private void <>m__Finally2() { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<ISentryEventExceptionProcessor> System.Collections.Generic.IEnumerable<Sentry.Extensibility.ISentryEventExceptionProcessor>.GetEnumerator() { }

		[DebuggerHidden]
		private ISentryEventExceptionProcessor System.Collections.Generic.IEnumerator<Sentry.Extensibility.ISentryEventExceptionProcessor>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <GetAllTransactionProcessors>d__116 : IEnumerable<ISentryTransactionProcessor>, IEnumerable, IEnumerator<ISentryTransactionProcessor>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private ISentryTransactionProcessor <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		[Nullable(0)]
		public Scope <>4__this; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private IEnumerator<ISentryTransactionProcessor> <>7__wrap1; //Field offset: 0x30

		private ISentryTransactionProcessor System.Collections.Generic.IEnumerator<Sentry.Extensibility.ISentryTransactionProcessor>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 5
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 5
		}

		[DebuggerHidden]
		public <GetAllTransactionProcessors>d__116(int <>1__state) { }

		private void <>m__Finally1() { }

		private void <>m__Finally2() { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<ISentryTransactionProcessor> System.Collections.Generic.IEnumerable<Sentry.Extensibility.ISentryTransactionProcessor>.GetEnumerator() { }

		[DebuggerHidden]
		private ISentryTransactionProcessor System.Collections.Generic.IEnumerator<Sentry.Extensibility.ISentryTransactionProcessor>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private readonly SentryOptions <Options>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private bool <Locked>k__BackingField; //Field offset: 0x18
	private readonly object _lastEventIdSync; //Field offset: 0x20
	private SentryId _lastEventId; //Field offset: 0x28
	private readonly object _evaluationSync; //Field offset: 0x38
	private bool _hasEvaluated; //Field offset: 0x40
	private readonly Lazy<ConcurrentBagLite<ISentryEventExceptionProcessor>> _lazyExceptionProcessors; //Field offset: 0x48
	private readonly Lazy<ConcurrentBagLite<ISentryEventProcessor>> _lazyEventProcessors; //Field offset: 0x50
	private readonly Lazy<ConcurrentBagLite<ISentryTransactionProcessor>> _lazyTransactionProcessors; //Field offset: 0x58
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private EventHandler<Scope> OnEvaluating; //Field offset: 0x60
	[CompilerGenerated]
	private Nullable<SentryLevel> <Level>k__BackingField; //Field offset: 0x68
	[Nullable(2)]
	private SentryRequest _request; //Field offset: 0x70
	private readonly SentryContexts _contexts; //Field offset: 0x78
	[Nullable(2)]
	private SentryUser _user; //Field offset: 0x80
	[CompilerGenerated]
	[Nullable(2)]
	private string <Release>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	[Nullable(2)]
	private string <Distribution>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	[Nullable(2)]
	private string <Environment>k__BackingField; //Field offset: 0x98
	[Nullable(2)]
	private string _fallbackTransactionName; //Field offset: 0xA0
	[Nullable(new IL2CPP_TYPE_U1[] {1, 2})]
	private readonly AsyncLocal<ITransactionTracer> _transaction; //Field offset: 0xA8
	[CompilerGenerated]
	private SentryPropagationContext <PropagationContext>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	[Nullable(2)]
	private SessionUpdate <SessionUpdate>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	private readonly SdkVersion <Sdk>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	private IReadOnlyList<string> <Fingerprint>k__BackingField; //Field offset: 0xC8
	private readonly ConcurrentQueueLite<Breadcrumb> _breadcrumbs; //Field offset: 0xD0
	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 2})]
	private readonly ConcurrentDictionary<string, object> _extra; //Field offset: 0xD8
	private readonly ConcurrentDictionary<string, string> _tags; //Field offset: 0xE0
	private readonly ConcurrentBagLite<SentryAttachment> _attachments; //Field offset: 0xE8
	[Nullable(2)]
	private ISpan _span; //Field offset: 0xF0
	private readonly ReaderWriterLockSlim _transactionLock; //Field offset: 0xF8

	public IReadOnlyCollection<SentryAttachment> Attachments
	{
		 get { } //Length: 8
	}

	public IReadOnlyCollection<Breadcrumb> Breadcrumbs
	{
		 get { } //Length: 8
	}

	public SentryContexts Contexts
	{
		 get { } //Length: 5
	}

	[Nullable(2)]
	public string Distribution
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
		[CompilerGenerated]
		[NullableContext(2)]
		 set { } //Length: 19
	}

	[Nullable(2)]
	public string Environment
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
		[CompilerGenerated]
		[NullableContext(2)]
		 set { } //Length: 19
	}

	internal ConcurrentBagLite<ISentryEventProcessor> EventProcessors
	{
		 get { } //Length: 68
	}

	internal ConcurrentBagLite<ISentryEventExceptionProcessor> ExceptionProcessors
	{
		 get { } //Length: 68
	}

	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 2})]
	public IReadOnlyDictionary<string, object> Extra
	{
		 get { } //Length: 8
	}

	public IReadOnlyList<string> Fingerprint
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	internal SentryId LastEventId
	{
		 set { } //Length: 144
	}

	public Nullable<SentryLevel> Level
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	internal bool Locked
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	internal SentryOptions Options
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	internal SentryPropagationContext PropagationContext
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	[Nullable(2)]
	public string Release
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
		[CompilerGenerated]
		[NullableContext(2)]
		 set { } //Length: 19
	}

	public SentryRequest Request
	{
		 get { } //Length: 106
	}

	public SdkVersion Sdk
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	[Nullable(2)]
	internal SessionUpdate SessionUpdate
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
		[CompilerGenerated]
		[NullableContext(2)]
		 set { } //Length: 19
	}

	[Nullable(2)]
	public ISpan Span
	{
		[NullableContext(2)]
		 get { } //Length: 236
	}

	public IReadOnlyDictionary<string, string> Tags
	{
		 get { } //Length: 8
	}

	[Nullable(2)]
	public ITransactionTracer Transaction
	{
		[NullableContext(2)]
		 get { } //Length: 275
		[NullableContext(2)]
		 set { } //Length: 765
	}

	[Nullable(2)]
	public string TransactionName
	{
		[NullableContext(2)]
		 get { } //Length: 87
		[NullableContext(2)]
		 set { } //Length: 149
	}

	internal ConcurrentBagLite<ISentryTransactionProcessor> TransactionProcessors
	{
		 get { } //Length: 68
	}

	public SentryUser User
	{
		 get { } //Length: 230
	}

	[Nullable(new IL2CPP_TYPE_U1[] {1, 2})]
	internal Action<SentryUser> UserChanged
	{
		 get { } //Length: 103
	}

	[NullableContext(2)]
	public Scope(SentryOptions options) { }

	[NullableContext(2)]
	internal Scope(SentryOptions options, SentryPropagationContext propagationContext) { }

	[CompilerGenerated]
	[NullableContext(2)]
	private void <get_UserChanged>b__41_0(SentryUser user) { }

	public void AddBreadcrumb(Breadcrumb breadcrumb) { }

	public void AddBreadcrumb(Breadcrumb breadcrumb, SentryHint hint) { }

	public void Apply(Scope other) { }

	public void Apply(object state) { }

	public void Apply(IEventLike other) { }

	public Scope Clone() { }

	internal void Evaluate() { }

	public IReadOnlyCollection<SentryAttachment> get_Attachments() { }

	public IReadOnlyCollection<Breadcrumb> get_Breadcrumbs() { }

	public SentryContexts get_Contexts() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public string get_Distribution() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public string get_Environment() { }

	internal ConcurrentBagLite<ISentryEventProcessor> get_EventProcessors() { }

	internal ConcurrentBagLite<ISentryEventExceptionProcessor> get_ExceptionProcessors() { }

	public IReadOnlyDictionary<string, object> get_Extra() { }

	[CompilerGenerated]
	public IReadOnlyList<string> get_Fingerprint() { }

	[CompilerGenerated]
	public Nullable<SentryLevel> get_Level() { }

	[CompilerGenerated]
	internal bool get_Locked() { }

	[CompilerGenerated]
	internal SentryOptions get_Options() { }

	[CompilerGenerated]
	internal SentryPropagationContext get_PropagationContext() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public string get_Release() { }

	public SentryRequest get_Request() { }

	[CompilerGenerated]
	public SdkVersion get_Sdk() { }

	[CompilerGenerated]
	[NullableContext(2)]
	internal SessionUpdate get_SessionUpdate() { }

	[NullableContext(2)]
	public ISpan get_Span() { }

	public IReadOnlyDictionary<string, string> get_Tags() { }

	[NullableContext(2)]
	public ITransactionTracer get_Transaction() { }

	[NullableContext(2)]
	public string get_TransactionName() { }

	internal ConcurrentBagLite<ISentryTransactionProcessor> get_TransactionProcessors() { }

	public SentryUser get_User() { }

	internal Action<SentryUser> get_UserChanged() { }

	[IteratorStateMachine(typeof(<GetAllEventProcessors>d__115))]
	public IEnumerable<ISentryEventProcessor> GetAllEventProcessors() { }

	[IteratorStateMachine(typeof(<GetAllExceptionProcessors>d__117))]
	public IEnumerable<ISentryEventExceptionProcessor> GetAllExceptionProcessors() { }

	[IteratorStateMachine(typeof(<GetAllTransactionProcessors>d__116))]
	public IEnumerable<ISentryTransactionProcessor> GetAllTransactionProcessors() { }

	[NullableContext(2)]
	internal void ResetTransaction(ITransactionTracer expectedCurrentTransaction) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public void set_Distribution(string value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public void set_Environment(string value) { }

	[CompilerGenerated]
	public void set_Fingerprint(IReadOnlyList<string> value) { }

	internal void set_LastEventId(SentryId value) { }

	[CompilerGenerated]
	public void set_Level(Nullable<SentryLevel> value) { }

	[CompilerGenerated]
	private void set_PropagationContext(SentryPropagationContext value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public void set_Release(string value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	internal void set_SessionUpdate(SessionUpdate value) { }

	[NullableContext(2)]
	public void set_Transaction(ITransactionTracer value) { }

	[NullableContext(2)]
	public void set_TransactionName(string value) { }

	public void SetExtra(string key, object value) { }

	internal void SetPropagationContext(SentryPropagationContext propagationContext) { }

	public void SetTag(string key, string value) { }

	public void UnsetTag(string key) { }

}
