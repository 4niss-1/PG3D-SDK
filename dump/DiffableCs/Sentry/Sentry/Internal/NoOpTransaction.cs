namespace Sentry.Internal;

[Nullable(0)]
[NullableContext(1)]
internal class NoOpTransaction : NoOpSpan, ITransactionTracer, ITransactionData, ISpanData, ITraceContext, IHasData, IHasTags, IHasExtra, ITransactionContext, IEventLike, ISpan, IDisposable
{
	[CompilerGenerated]
	private static readonly ITransactionTracer <Instance>k__BackingField; //Field offset: 0x0

	public IReadOnlyCollection<Breadcrumb> Breadcrumbs
	{
		 get { } //Length: 78
	}

	public SentryContexts Contexts
	{
		 get { } //Length: 68
	}

	[Nullable(2)]
	public string Distribution
	{
		[NullableContext(2)]
		 get { } //Length: 18
		[NullableContext(2)]
		 set { } //Length: 3
	}

	[Nullable(2)]
	public string Environment
	{
		[NullableContext(2)]
		 get { } //Length: 3
		[NullableContext(2)]
		 set { } //Length: 3
	}

	public IReadOnlyList<string> Fingerprint
	{
		 get { } //Length: 78
		 set { } //Length: 3
	}

	public static ITransactionTracer Instance
	{
		[CompilerGenerated]
		 get { } //Length: 78
	}

	public Nullable<SentryLevel> Level
	{
		 get { } //Length: 3
		 set { } //Length: 3
	}

	public virtual string Name
	{
		 get { } //Length: 18
		 set { } //Length: 3
	}

	public TransactionNameSource NameSource
	{
		 get { } //Length: 3
	}

	[Nullable(2)]
	public string Platform
	{
		[NullableContext(2)]
		 get { } //Length: 3
	}

	[Nullable(2)]
	public string Release
	{
		[NullableContext(2)]
		 get { } //Length: 3
		[NullableContext(2)]
		 set { } //Length: 3
	}

	public SentryRequest Request
	{
		 get { } //Length: 68
	}

	public SdkVersion Sdk
	{
		 get { } //Length: 64
	}

	public virtual IReadOnlyCollection<ISpan> Spans
	{
		 get { } //Length: 78
	}

	[Nullable(2)]
	public string TransactionName
	{
		[NullableContext(2)]
		 get { } //Length: 3
		[NullableContext(2)]
		 set { } //Length: 3
	}

	public SentryUser User
	{
		 get { } //Length: 68
	}

	private static NoOpTransaction() { }

	protected NoOpTransaction() { }

	public void AddBreadcrumb(Breadcrumb breadcrumb) { }

	public IReadOnlyCollection<Breadcrumb> get_Breadcrumbs() { }

	public SentryContexts get_Contexts() { }

	[NullableContext(2)]
	public string get_Distribution() { }

	[NullableContext(2)]
	public string get_Environment() { }

	public IReadOnlyList<string> get_Fingerprint() { }

	[CompilerGenerated]
	public static ITransactionTracer get_Instance() { }

	public Nullable<SentryLevel> get_Level() { }

	public virtual string get_Name() { }

	public TransactionNameSource get_NameSource() { }

	[NullableContext(2)]
	public string get_Platform() { }

	[NullableContext(2)]
	public string get_Release() { }

	public SentryRequest get_Request() { }

	public SdkVersion get_Sdk() { }

	public virtual IReadOnlyCollection<ISpan> get_Spans() { }

	[NullableContext(2)]
	public string get_TransactionName() { }

	public SentryUser get_User() { }

	[NullableContext(2)]
	public ISpan GetLastActiveSpan() { }

	[NullableContext(2)]
	public void set_Distribution(string value) { }

	[NullableContext(2)]
	public void set_Environment(string value) { }

	public void set_Fingerprint(IReadOnlyList<string> value) { }

	public void set_Level(Nullable<SentryLevel> value) { }

	public virtual void set_Name(string value) { }

	[NullableContext(2)]
	public void set_Release(string value) { }

	[NullableContext(2)]
	public void set_TransactionName(string value) { }

}
