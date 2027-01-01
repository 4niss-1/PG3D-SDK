namespace UnityEngine.AdaptivePerformance;

internal class AdaptivePerformanceManager : MonoBehaviour, IAdaptivePerformance, IThermalStatus, IPerformanceStatus, IDevicePerformanceControl, IDevelopmentSettings, IPerformanceModeStatus
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private ThermalEventHandler ThermalEvent; //Field offset: 0x20
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private PerformanceBottleneckChangeHandler PerformanceBottleneckChangeEvent; //Field offset: 0x28
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private PerformanceLevelChangeHandler PerformanceLevelChangeEvent; //Field offset: 0x30
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private PerformanceBoostChangeHandler PerformanceBoostChangeEvent; //Field offset: 0x38
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private PerformanceModeEventHandler PerformanceModeEvent; //Field offset: 0x40
	private bool m_JustResumed; //Field offset: 0x48
	private int m_RequestedCpuLevel; //Field offset: 0x4C
	private int m_RequestedGpuLevel; //Field offset: 0x50
	private bool m_NewUserPerformanceLevelRequest; //Field offset: 0x54
	private bool m_RequestedCpuBoost; //Field offset: 0x55
	private bool m_RequestedGpuBoost; //Field offset: 0x56
	private bool m_NewUserCpuPerformanceBoostRequest; //Field offset: 0x57
	private bool m_NewUserGpuPerformanceBoostRequest; //Field offset: 0x58
	private ThermalMetrics m_ThermalMetrics; //Field offset: 0x5C
	private PerformanceMetrics m_PerformanceMetrics; //Field offset: 0x68
	private FrameTiming m_FrameTiming; //Field offset: 0x84
	private PerformanceMode m_PerformanceMode; //Field offset: 0x9C
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private int <LoggingFrequencyInFrames>k__BackingField; //Field offset: 0xA0
	private bool m_AutomaticPerformanceControl; //Field offset: 0xA4
	private bool m_AutomaticPerformanceControlChanged; //Field offset: 0xA5
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private AdaptivePerformanceIndexer <Indexer>k__BackingField; //Field offset: 0xA8
	private IAdaptivePerformanceSettings m_Settings; //Field offset: 0xB0
	private AdaptivePerformanceSubsystem m_Subsystem; //Field offset: 0xB8
	private DevicePerformanceControlImpl m_DevicePerfControl; //Field offset: 0xC0
	private AutoPerformanceLevelController m_AutoPerformanceLevelController; //Field offset: 0xC8
	private AutoPerformanceModeController m_AutoPerformanceModeController; //Field offset: 0xD0
	private CpuTimeProvider m_CpuFrameTimeProvider; //Field offset: 0xD8
	private GpuTimeProvider m_GpuFrameTimeProvider; //Field offset: 0xE0
	private IApplicationLifecycle m_AppLifecycle; //Field offset: 0xE8
	private TemperatureTrend m_TemperatureTrend; //Field offset: 0xF0
	private bool m_UseProviderOverallFrameTime; //Field offset: 0xF8
	private WaitForEndOfFrame m_WaitForEndOfFrame; //Field offset: 0x100
	private int m_FrameCount; //Field offset: 0x108
	private RunningAverage m_OverallFrameTime; //Field offset: 0x110
	private float m_OverallFrameTimeAccu; //Field offset: 0x118
	private RunningAverage m_GpuFrameTime; //Field offset: 0x120
	private RunningAverage m_CpuFrameTime; //Field offset: 0x128

	public event PerformanceBoostChangeHandler PerformanceBoostChangeEvent
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public event PerformanceBottleneckChangeHandler PerformanceBottleneckChangeEvent
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public event PerformanceLevelChangeHandler PerformanceLevelChangeEvent
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public event PerformanceModeEventHandler PerformanceModeEvent
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public event ThermalEventHandler ThermalEvent
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public bool Active
	{
		 get { } //Length: 311
	}

	public bool AutomaticPerformanceControl
	{
		 get { } //Length: 10
		 set { } //Length: 14
	}

	public int CpuLevel
	{
		 get { } //Length: 6
		 set { } //Length: 8
	}

	public bool CpuPerformanceBoost
	{
		 get { } //Length: 7
		 set { } //Length: 8
	}

	public IDevelopmentSettings DevelopmentSettings
	{
		 get { } //Length: 6
	}

	public IDevicePerformanceControl DevicePerformanceControl
	{
		 get { } //Length: 6
	}

	public FrameTiming FrameTiming
	{
		 get { } //Length: 27
	}

	public int GpuLevel
	{
		 get { } //Length: 6
		 set { } //Length: 8
	}

	public bool GpuPerformanceBoost
	{
		 get { } //Length: 7
		 set { } //Length: 8
	}

	public AdaptivePerformanceIndexer Indexer
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public bool Initialized
	{
		 get { } //Length: 289
	}

	public bool Logging
	{
		 get { } //Length: 78
		 set { } //Length: 83
	}

	public int LoggingFrequencyInFrames
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public int MaxCpuPerformanceLevel
	{
		 get { } //Length: 114
	}

	public int MaxGpuPerformanceLevel
	{
		 get { } //Length: 117
	}

	public PerformanceControlMode PerformanceControlMode
	{
		 get { } //Length: 27
	}

	public PerformanceMetrics PerformanceMetrics
	{
		 get { } //Length: 30
	}

	public PerformanceMode PerformanceMode
	{
		 get { } //Length: 9
	}

	public IPerformanceModeStatus PerformanceModeStatus
	{
		 get { } //Length: 6
	}

	public IPerformanceStatus PerformanceStatus
	{
		 get { } //Length: 6
	}

	public IAdaptivePerformanceSettings Settings
	{
		 get { } //Length: 10
		private set { } //Length: 19
	}

	public AdaptivePerformanceSubsystem Subsystem
	{
		 get { } //Length: 10
	}

	public ThermalMetrics ThermalMetrics
	{
		 get { } //Length: 19
	}

	public IThermalStatus ThermalStatus
	{
		 get { } //Length: 6
	}

	public AdaptivePerformanceManager() { }

	private void AccumulateTimingValue(ref float accu, float newValue) { }

	[CompilerGenerated]
	public void add_PerformanceBoostChangeEvent(PerformanceBoostChangeHandler value) { }

	[CompilerGenerated]
	public void add_PerformanceBottleneckChangeEvent(PerformanceBottleneckChangeHandler value) { }

	[CompilerGenerated]
	public void add_PerformanceLevelChangeEvent(PerformanceLevelChangeHandler value) { }

	[CompilerGenerated]
	public void add_PerformanceModeEvent(PerformanceModeEventHandler value) { }

	[CompilerGenerated]
	public void add_ThermalEvent(ThermalEventHandler value) { }

	private void AddNonNegativeValue(RunningAverage runningAverage, float value) { }

	private void AppendFrameTiming(string label, float averageSeconds, float currentSeconds) { }

	public void Awake() { }

	private void CollectProfilerStats() { }

	public void DeinitializeAdaptivePerformance() { }

	public static float EffectiveTargetFrameRate() { }

	public bool get_Active() { }

	public bool get_AutomaticPerformanceControl() { }

	public int get_CpuLevel() { }

	public bool get_CpuPerformanceBoost() { }

	public IDevelopmentSettings get_DevelopmentSettings() { }

	public IDevicePerformanceControl get_DevicePerformanceControl() { }

	public FrameTiming get_FrameTiming() { }

	public int get_GpuLevel() { }

	public bool get_GpuPerformanceBoost() { }

	[CompilerGenerated]
	public AdaptivePerformanceIndexer get_Indexer() { }

	public bool get_Initialized() { }

	public bool get_Logging() { }

	[CompilerGenerated]
	public int get_LoggingFrequencyInFrames() { }

	public int get_MaxCpuPerformanceLevel() { }

	public int get_MaxGpuPerformanceLevel() { }

	public PerformanceControlMode get_PerformanceControlMode() { }

	public PerformanceMetrics get_PerformanceMetrics() { }

	public PerformanceMode get_PerformanceMode() { }

	public IPerformanceModeStatus get_PerformanceModeStatus() { }

	public IPerformanceStatus get_PerformanceStatus() { }

	public IAdaptivePerformanceSettings get_Settings() { }

	public AdaptivePerformanceSubsystem get_Subsystem() { }

	public ThermalMetrics get_ThermalMetrics() { }

	public IThermalStatus get_ThermalStatus() { }

	private static bool HasFeature(Feature flags, Feature feature) { }

	public void InitializeAdaptivePerformance() { }

	public void LateUpdate() { }

	private void LogAdaptivePerformanceStatus() { }

	private void LogBoostEvent(PerformanceBoostChangeEventArgs ev) { }

	private void LogBottleneckEvent(PerformanceBottleneckChangeEventArgs ev) { }

	private void LogPerformanceLevelEvent(PerformanceLevelChangeEventArgs ev) { }

	private void LogPerformanceModeEvent(PerformanceMode performanceMode) { }

	private void LogThermalEvent(ThermalMetrics ev) { }

	public void OnApplicationPause(bool pause) { }

	public void OnDestroy() { }

	[CompilerGenerated]
	public void remove_PerformanceBoostChangeEvent(PerformanceBoostChangeHandler value) { }

	[CompilerGenerated]
	public void remove_PerformanceBottleneckChangeEvent(PerformanceBottleneckChangeHandler value) { }

	[CompilerGenerated]
	public void remove_PerformanceLevelChangeEvent(PerformanceLevelChangeHandler value) { }

	[CompilerGenerated]
	public void remove_PerformanceModeEvent(PerformanceModeEventHandler value) { }

	[CompilerGenerated]
	public void remove_ThermalEvent(ThermalEventHandler value) { }

	public void set_AutomaticPerformanceControl(bool value) { }

	public void set_CpuLevel(int value) { }

	public void set_CpuPerformanceBoost(bool value) { }

	public void set_GpuLevel(int value) { }

	public void set_GpuPerformanceBoost(bool value) { }

	[CompilerGenerated]
	private void set_Indexer(AdaptivePerformanceIndexer value) { }

	public void set_Logging(bool value) { }

	[CompilerGenerated]
	public void set_LoggingFrequencyInFrames(int value) { }

	private void set_Settings(IAdaptivePerformanceSettings value) { }

	public void StartAdaptivePerformance() { }

	public void StopAdaptivePerformance() { }

	public bool SupportedFeature(Feature feature) { }

	private static string ToStringWithSign(int x) { }

	public void Update() { }

	private void UpdateSubsystem() { }

	private static bool WillCurrentFrameRender() { }

}
