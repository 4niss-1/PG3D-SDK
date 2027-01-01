namespace Sentry.Unity;

[Nullable(0)]
[NullableContext(2)]
internal sealed class SentrySystemInfoAdapter : ISentrySystemInfo
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<string> <>9__11_0; //Field offset: 0x8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<string> <>9__17_0; //Field offset: 0x10
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<string> <>9__19_0; //Field offset: 0x18
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<string> <>9__27_0; //Field offset: 0x20
		[Nullable(0)]
		public static Func<bool> <>9__33_0; //Field offset: 0x28
		[Nullable(0)]
		public static Func<bool> <>9__55_0; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<string> <>9__61_0; //Field offset: 0x38
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<string> <>9__63_0; //Field offset: 0x40
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<string> <>9__65_0; //Field offset: 0x48
		[Nullable(0)]
		public static Func<DateTimeOffset> <>9__67_0; //Field offset: 0x50

		private static <>c() { }

		public <>c() { }

		[NullableContext(1)]
		internal string <get_CopyTextureSupport>b__63_0() { }

		[NullableContext(1)]
		internal string <get_DeviceModel>b__19_0() { }

		[NullableContext(1)]
		internal string <get_DeviceType>b__11_0() { }

		[NullableContext(1)]
		internal string <get_DeviceUniqueIdentifier>b__17_0() { }

		[NullableContext(1)]
		internal string <get_GraphicsDeviceVendorId>b__27_0() { }

		internal bool <get_GraphicsMultiThreaded>b__33_0() { }

		internal bool <get_IsDebugBuild>b__55_0() { }

		[NullableContext(1)]
		internal string <get_RenderingThreadingMode>b__65_0() { }

		internal DateTimeOffset <get_StartTime>b__67_0() { }

		[NullableContext(1)]
		internal string <get_TargetFrameRate>b__61_0() { }

	}

	[Nullable(1)]
	public static readonly SentrySystemInfoAdapter Instance; //Field offset: 0x0

	[Nullable(1)]
	public Lazy<string> CopyTextureSupport
	{
		[NullableContext(1)]
		 get { } //Length: 287
	}

	public string CpuDescription
	{
		 get { } //Length: 7
	}

	[Nullable(1)]
	public Lazy<string> DeviceModel
	{
		[NullableContext(1)]
		 get { } //Length: 287
	}

	public string DeviceName
	{
		 get { } //Length: 403
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public Lazy<string> DeviceType
	{
		 get { } //Length: 287
	}

	[Nullable(1)]
	public Lazy<string> DeviceUniqueIdentifier
	{
		[NullableContext(1)]
		 get { } //Length: 287
	}

	public string EditorVersion
	{
		 get { } //Length: 64
	}

	public Nullable<int> GraphicsDeviceId
	{
		 get { } //Length: 77
	}

	public string GraphicsDeviceName
	{
		 get { } //Length: 7
	}

	public string GraphicsDeviceType
	{
		 get { } //Length: 81
	}

	public string GraphicsDeviceVendor
	{
		 get { } //Length: 7
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public Lazy<string> GraphicsDeviceVendorId
	{
		 get { } //Length: 287
	}

	public string GraphicsDeviceVersion
	{
		 get { } //Length: 7
	}

	public Nullable<int> GraphicsMemorySize
	{
		 get { } //Length: 77
	}

	public Lazy<bool> GraphicsMultiThreaded
	{
		 get { } //Length: 287
	}

	public Nullable<int> GraphicsShaderLevel
	{
		 get { } //Length: 77
	}

	public Nullable<bool> GraphicsUVStartsAtTop
	{
		 get { } //Length: 76
	}

	public string InstallMode
	{
		 get { } //Length: 114
	}

	[Nullable(1)]
	public Lazy<bool> IsDebugBuild
	{
		[NullableContext(1)]
		 get { } //Length: 287
	}

	public Nullable<int> MainThreadId
	{
		 get { } //Length: 97
	}

	public Nullable<int> MaxTextureSize
	{
		 get { } //Length: 77
	}

	public string NpotSupport
	{
		 get { } //Length: 81
	}

	public string OperatingSystem
	{
		 get { } //Length: 7
	}

	public Nullable<int> ProcessorCount
	{
		 get { } //Length: 77
	}

	[Nullable(1)]
	public Lazy<string> RenderingThreadingMode
	{
		[NullableContext(1)]
		 get { } //Length: 287
	}

	public Lazy<DateTimeOffset> StartTime
	{
		 get { } //Length: 287
	}

	public Nullable<bool> SupportsComputeShaders
	{
		 get { } //Length: 76
	}

	public Nullable<bool> SupportsDrawCallInstancing
	{
		 get { } //Length: 76
	}

	public Nullable<bool> SupportsGeometryShaders
	{
		 get { } //Length: 76
	}

	public Nullable<bool> SupportsRayTracing
	{
		 get { } //Length: 76
	}

	public Nullable<bool> SupportsVibration
	{
		 get { } //Length: 76
	}

	public Nullable<int> SystemMemorySize
	{
		 get { } //Length: 77
	}

	[Nullable(1)]
	public Lazy<string> TargetFrameRate
	{
		[NullableContext(1)]
		 get { } //Length: 287
	}

	private static SentrySystemInfoAdapter() { }

	private SentrySystemInfoAdapter() { }

	[NullableContext(1)]
	public Lazy<string> get_CopyTextureSupport() { }

	public string get_CpuDescription() { }

	[NullableContext(1)]
	public Lazy<string> get_DeviceModel() { }

	public string get_DeviceName() { }

	public Lazy<string> get_DeviceType() { }

	[NullableContext(1)]
	public Lazy<string> get_DeviceUniqueIdentifier() { }

	public string get_EditorVersion() { }

	public Nullable<int> get_GraphicsDeviceId() { }

	public string get_GraphicsDeviceName() { }

	public string get_GraphicsDeviceType() { }

	public string get_GraphicsDeviceVendor() { }

	public Lazy<string> get_GraphicsDeviceVendorId() { }

	public string get_GraphicsDeviceVersion() { }

	public Nullable<int> get_GraphicsMemorySize() { }

	public Lazy<bool> get_GraphicsMultiThreaded() { }

	public Nullable<int> get_GraphicsShaderLevel() { }

	public Nullable<bool> get_GraphicsUVStartsAtTop() { }

	public string get_InstallMode() { }

	[NullableContext(1)]
	public Lazy<bool> get_IsDebugBuild() { }

	public Nullable<int> get_MainThreadId() { }

	public Nullable<int> get_MaxTextureSize() { }

	public string get_NpotSupport() { }

	public string get_OperatingSystem() { }

	public Nullable<int> get_ProcessorCount() { }

	[NullableContext(1)]
	public Lazy<string> get_RenderingThreadingMode() { }

	public Lazy<DateTimeOffset> get_StartTime() { }

	public Nullable<bool> get_SupportsComputeShaders() { }

	public Nullable<bool> get_SupportsDrawCallInstancing() { }

	public Nullable<bool> get_SupportsGeometryShaders() { }

	public Nullable<bool> get_SupportsRayTracing() { }

	public Nullable<bool> get_SupportsVibration() { }

	public Nullable<int> get_SystemMemorySize() { }

	[NullableContext(1)]
	public Lazy<string> get_TargetFrameRate() { }

}
