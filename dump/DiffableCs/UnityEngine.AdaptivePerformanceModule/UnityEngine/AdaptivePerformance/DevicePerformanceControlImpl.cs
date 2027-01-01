namespace UnityEngine.AdaptivePerformance;

internal class DevicePerformanceControlImpl : IDevicePerformanceControl
{
	private IDevicePerformanceLevelControl m_PerformanceLevelControl; //Field offset: 0x10
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private PerformanceControlMode <PerformanceControlMode>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private int <CpuLevel>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private int <GpuLevel>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private int <CurrentCpuLevel>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private int <CurrentGpuLevel>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private bool <CpuPerformanceBoost>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private bool <GpuPerformanceBoost>k__BackingField; //Field offset: 0x2D

	public int CpuLevel
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool CpuPerformanceBoost
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public int CurrentCpuLevel
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public int CurrentGpuLevel
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public int GpuLevel
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool GpuPerformanceBoost
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public int MaxCpuPerformanceLevel
	{
		 get { } //Length: 79
	}

	public int MaxGpuPerformanceLevel
	{
		 get { } //Length: 82
	}

	public PerformanceControlMode PerformanceControlMode
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public DevicePerformanceControlImpl(IDevicePerformanceLevelControl performanceLevelControl) { }

	private int ComputeDelta(int oldLevel, int newLevel) { }

	[CompilerGenerated]
	public int get_CpuLevel() { }

	[CompilerGenerated]
	public bool get_CpuPerformanceBoost() { }

	[CompilerGenerated]
	public int get_CurrentCpuLevel() { }

	[CompilerGenerated]
	public int get_CurrentGpuLevel() { }

	[CompilerGenerated]
	public int get_GpuLevel() { }

	[CompilerGenerated]
	public bool get_GpuPerformanceBoost() { }

	public int get_MaxCpuPerformanceLevel() { }

	public int get_MaxGpuPerformanceLevel() { }

	[CompilerGenerated]
	public PerformanceControlMode get_PerformanceControlMode() { }

	[CompilerGenerated]
	public void set_CpuLevel(int value) { }

	[CompilerGenerated]
	public void set_CpuPerformanceBoost(bool value) { }

	[CompilerGenerated]
	public void set_CurrentCpuLevel(int value) { }

	[CompilerGenerated]
	public void set_CurrentGpuLevel(int value) { }

	[CompilerGenerated]
	public void set_GpuLevel(int value) { }

	[CompilerGenerated]
	public void set_GpuPerformanceBoost(bool value) { }

	[CompilerGenerated]
	public void set_PerformanceControlMode(PerformanceControlMode value) { }

	public bool Update(out PerformanceLevelChangeEventArgs changeArgs) { }

}
