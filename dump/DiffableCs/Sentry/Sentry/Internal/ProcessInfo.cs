namespace Sentry.Internal;

[Nullable(0)]
[NullableContext(1)]
internal class ProcessInfo
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass15_0
	{
		[Nullable(0)]
		public ProcessInfo <>4__this; //Field offset: 0x10
		[Nullable(0)]
		public SentryOptions options; //Field offset: 0x18

		public <>c__DisplayClass15_0() { }

		[NullableContext(0)]
		internal Task <.ctor>b__1(Task _) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass15_1
	{
		[Nullable(0)]
		public Func<DateTimeOffset> preciseStartupTimeFunc; //Field offset: 0x10
		[Nullable(0)]
		public <>c__DisplayClass15_0 CS$<>8__locals1; //Field offset: 0x18

		public <>c__DisplayClass15_1() { }

		internal void <.ctor>b__0() { }

	}

	[CompilerGenerated]
	private static class <>O
	{
		[Nullable(0)]
		public static Func<DateTimeOffset> <0>__GetStartupTime; //Field offset: 0x0

	}

	[Nullable(2)]
	internal static ProcessInfo Instance; //Field offset: 0x0
	[CompilerGenerated]
	private Nullable<DateTimeOffset> <StartupTime>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Nullable<DateTimeOffset> <BootTime>k__BackingField; //Field offset: 0x28
	private Task _preciseAppStartupTask; //Field offset: 0x40
	private Nullable<int> _id; //Field offset: 0x48

	internal Nullable<DateTimeOffset> BootTime
	{
		[CompilerGenerated]
		 get { } //Length: 21
	}

	private Task PreciseAppStartupTask
	{
		 set { } //Length: 47
	}

	internal Nullable<DateTimeOffset> StartupTime
	{
		[CompilerGenerated]
		 get { } //Length: 21
		[CompilerGenerated]
		private set { } //Length: 18
	}

	internal ProcessInfo(SentryOptions options, Func<DateTimeOffset> findPreciseStartupTime = null) { }

	public Nullable<bool> ApplicationIsActivated(SentryOptions options) { }

	[CompilerGenerated]
	internal Nullable<DateTimeOffset> get_BootTime() { }

	[CompilerGenerated]
	internal Nullable<DateTimeOffset> get_StartupTime() { }

	private Nullable<int> GetCurrentProcessId(SentryOptions options) { }

	private static nint GetForegroundWindow() { }

	public Nullable<int> GetId(SentryOptions options) { }

	private static DateTimeOffset GetStartupTime() { }

	private static int GetWindowThreadProcessId(nint handle, out int processId) { }

	private void set_PreciseAppStartupTask(Task value) { }

	[CompilerGenerated]
	private void set_StartupTime(Nullable<DateTimeOffset> value) { }

}
