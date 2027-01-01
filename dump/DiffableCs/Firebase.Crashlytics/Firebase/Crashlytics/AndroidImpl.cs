namespace Firebase.Crashlytics;

internal class AndroidImpl : Impl
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass10_0
	{
		public AndroidImpl <>4__this; //Field offset: 0x10
		public string key; //Field offset: 0x18
		public string value; //Field offset: 0x20

		public <>c__DisplayClass10_0() { }

		internal void <SetCustomKey>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass11_0
	{
		public AndroidImpl <>4__this; //Field offset: 0x10
		public string identifier; //Field offset: 0x18

		public <>c__DisplayClass11_0() { }

		internal void <SetUserId>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass12_0
	{
		public AndroidImpl <>4__this; //Field offset: 0x10
		public LoggedException loggedException; //Field offset: 0x18
		public StackFrames frames; //Field offset: 0x20

		public <>c__DisplayClass12_0() { }

		internal void <LogException>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass13_0
	{
		public AndroidImpl <>4__this; //Field offset: 0x10
		public LoggedException loggedException; //Field offset: 0x18
		public StackFrames frames; //Field offset: 0x20

		public <>c__DisplayClass13_0() { }

		internal void <LogExceptionAsFatal>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass9_0
	{
		public AndroidImpl <>4__this; //Field offset: 0x10
		public string message; //Field offset: 0x18

		public <>c__DisplayClass9_0() { }

		internal void <Log>b__0() { }

	}

	private FirebaseCrashlyticsInternal crashlyticsInternal; //Field offset: 0x10
	private readonly FirebaseApp firebaseApp; //Field offset: 0x18

	internal AndroidImpl() { }

	private void CallInternalMethod(Action methodCall, string operation) { }

	private void Dispose() { }

	protected override void Finalize() { }

	public override bool IsSDKInitialized() { }

	public override void Log(string message) { }

	public override void LogException(Exception exception) { }

	public override void LogExceptionAsFatal(Exception exception) { }

	private void LogOperationFailedWarningDueToShutdown(string operation) { }

	public override void SetCustomKey(string key, string value) { }

	public override void SetUserId(string identifier) { }

}
