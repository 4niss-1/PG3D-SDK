namespace Sentry.Unity.Native;

[Nullable(0)]
[NullableContext(1)]
internal static class SentryNativeBridge
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass28_0
	{
		public nint format; //Field offset: 0x10
		[Nullable(0)]
		public string message; //Field offset: 0x18
		public nint args; //Field offset: 0x20

		public <>c__DisplayClass28_0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass28_1
	{
		public int formattedLength; //Field offset: 0x10
		public VaListLinux64 argsStruct; //Field offset: 0x14
		[Nullable(0)]
		public <>c__DisplayClass28_0 CS$<>8__locals1; //Field offset: 0x30

		public <>c__DisplayClass28_1() { }

		internal void <nativeLogImpl>b__0(nint argsPtr) { }

		internal void <nativeLogImpl>b__1(nint buffer) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass28_2
	{
		public nint buffer; //Field offset: 0x10
		[Nullable(0)]
		public <>c__DisplayClass28_1 CS$<>8__locals2; //Field offset: 0x18

		public <>c__DisplayClass28_2() { }

		internal void <nativeLogImpl>b__2(nint argsPtr) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass28_3
	{
		public int formattedLength; //Field offset: 0x10
		[Nullable(0)]
		public <>c__DisplayClass28_0 CS$<>8__locals3; //Field offset: 0x18

		public <>c__DisplayClass28_3() { }

		internal void <nativeLogImpl>b__3(nint buffer) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass34_0`1
	{
		[Nullable(0)]
		public T structure; //Field offset: 0x0
		[Nullable(0)]
		public Action<nint> action; //Field offset: 0x0

		public <>c__DisplayClass34_0`1() { }

		internal void <WithMarshalledStruct>b__0(nint ptr) { }

	}

	[NullableContext(0)]
	[UnmanagedFunctionPointer(CallingConvention::Cdecl (2), SetLastError = True)]
	private delegate sentry_logger_function_t
	{

		public sentry_logger_function_t(object object, nint method) { }

		public virtual void Invoke(int level, nint message, nint argsAddress, nint userData) { }

	}

	[NullableContext(0)]
	private struct VaListLinux64
	{
		private uint gp_offset; //Field offset: 0x0
		private uint fp_offset; //Field offset: 0x4
		private nint overflow_arg_area; //Field offset: 0x8
		private nint reg_save_area; //Field offset: 0x10

	}

	[Nullable(2)]
	private static IDiagnosticLogger Logger; //Field offset: 0x0
	private static bool UseLibC; //Field offset: 0x8
	private static bool IsWindows; //Field offset: 0x9

	internal static void AppHangHeartbeat() { }

	public static void Close() { }

	internal static string GetDatabasePath(SentryUnityOptions options, IApplication application = null) { }

	internal static bool HandleCrashedLastRun(SentryUnityOptions options) { }

	public static bool Init(SentryUnityOptions options) { }

	[MonoPInvokeCallback(typeof(sentry_logger_function_t))]
	private static void nativeLog(int cLevel, nint format, nint args, nint userData) { }

	private static void nativeLogImpl(int cLevel, nint format, nint args, nint userData) { }

	internal static void ReinstallBackend() { }

	private static void sentry_app_hang_heartbeat() { }

	private static int sentry_clear_crashed_last_run() { }

	private static int sentry_close() { }

	private static int sentry_get_crashed_last_run() { }

	private static int sentry_init(nint options) { }

	private static nint sentry_options_new() { }

	private static void sentry_options_set_app_hang_timeout(nint options, ulong timeout) { }

	private static void sentry_options_set_attach_screenshot(nint options, int attachScreenshot) { }

	private static void sentry_options_set_auto_session_tracking(nint options, int debug) { }

	private static void sentry_options_set_database_path(nint options, string path) { }

	private static void sentry_options_set_database_pathw(nint options, string path) { }

	private static void sentry_options_set_debug(nint options, int debug) { }

	private static void sentry_options_set_dsn(nint options, string dsn) { }

	private static void sentry_options_set_enable_app_hang_tracking(nint options, int enabled) { }

	private static void sentry_options_set_enable_logs(nint options, int enable_logs) { }

	private static void sentry_options_set_enable_metrics(nint options, int enable_metrics) { }

	private static void sentry_options_set_environment(nint options, string environment) { }

	private static void sentry_options_set_logger(nint options, sentry_logger_function_t logger, nint userData) { }

	private static void sentry_options_set_release(nint options, string release) { }

	private static void sentry_options_set_sample_rate(nint options, double rate) { }

	private static void sentry_options_set_shutdown_timeout(nint options, ulong shutdown_timeout) { }

	private static void sentry_reinstall_backend() { }

	private static int vsnprintf(nint buffer, nuint bufferSize, nint format, nint args) { }

	private static int vsnprintf_linux(nint buffer, nuint bufferSize, nint format, nint args) { }

	private static int vsnprintf_windows(nint buffer, nuint bufferSize, nint format, nint args) { }

	private static void WithAllocatedPtr(int size, Action<nint> action) { }

	private static void WithMarshalledStruct(T structure, Action<nint> action) { }

}
