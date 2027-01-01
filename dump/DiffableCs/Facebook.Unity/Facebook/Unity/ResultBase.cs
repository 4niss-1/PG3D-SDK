namespace Facebook.Unity;

internal abstract class ResultBase : IInternalResult, IResult
{
	[CompilerGenerated]
	private string <Error>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private IDictionary<string, string> <ErrorDictionary>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private IDictionary<string, object> <ResultDictionary>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private string <RawResult>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private bool <Cancelled>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private string <CallbackId>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private Nullable<long> <CanvasErrorCode>k__BackingField; //Field offset: 0x40

	public virtual string CallbackId
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		protected set { } //Length: 13
	}

	public virtual bool Cancelled
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		protected set { } //Length: 4
	}

	protected Nullable<long> CanvasErrorCode
	{
		[CompilerGenerated]
		 get { } //Length: 11
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public virtual string Error
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		protected set { } //Length: 13
	}

	public virtual IDictionary<string, string> ErrorDictionary
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		protected set { } //Length: 13
	}

	public virtual string RawResult
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		protected set { } //Length: 13
	}

	public virtual IDictionary<string, object> ResultDictionary
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		protected set { } //Length: 13
	}

	internal ResultBase(ResultContainer result) { }

	internal ResultBase(ResultContainer result, string error, bool cancelled) { }

	[CompilerGenerated]
	public virtual string get_CallbackId() { }

	[CompilerGenerated]
	public virtual bool get_Cancelled() { }

	[CompilerGenerated]
	protected Nullable<long> get_CanvasErrorCode() { }

	[CompilerGenerated]
	public virtual string get_Error() { }

	[CompilerGenerated]
	public virtual IDictionary<string, string> get_ErrorDictionary() { }

	[CompilerGenerated]
	public virtual string get_RawResult() { }

	[CompilerGenerated]
	public virtual IDictionary<string, object> get_ResultDictionary() { }

	private static string GetCallbackId(IDictionary<string, object> result) { }

	private static bool GetCancelledValue(IDictionary<string, object> result) { }

	private static string GetErrorValue(IDictionary<string, object> result) { }

	protected void Init(ResultContainer result, string error, bool cancelled, string callbackId) { }

	[CompilerGenerated]
	protected virtual void set_CallbackId(string value) { }

	[CompilerGenerated]
	protected virtual void set_Cancelled(bool value) { }

	[CompilerGenerated]
	private void set_CanvasErrorCode(Nullable<long> value) { }

	[CompilerGenerated]
	protected virtual void set_Error(string value) { }

	[CompilerGenerated]
	protected virtual void set_ErrorDictionary(IDictionary<string, string> value) { }

	[CompilerGenerated]
	protected virtual void set_RawResult(string value) { }

	[CompilerGenerated]
	protected virtual void set_ResultDictionary(IDictionary<string, object> value) { }

	public override string ToString() { }

}
