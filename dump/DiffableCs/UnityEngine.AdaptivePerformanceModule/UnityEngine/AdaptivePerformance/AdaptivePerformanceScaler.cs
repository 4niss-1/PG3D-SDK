namespace UnityEngine.AdaptivePerformance;

public abstract class AdaptivePerformanceScaler : ScriptableObject
{
	private AdaptivePerformanceIndexer m_Indexer; //Field offset: 0x18
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private int <CurrentLevel>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private int <GpuImpact>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private int <CpuImpact>k__BackingField; //Field offset: 0x28
	private int m_OverrideLevel; //Field offset: 0x2C
	[SerializeField]
	private AdaptivePerformanceScalerSettingsBase m_defaultSetting; //Field offset: 0x30
	protected IAdaptivePerformanceSettings m_Settings; //Field offset: 0x38

	public int CpuImpact
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		internal set { } //Length: 4
	}

	public int CurrentLevel
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public AdaptivePerformanceScalerSettingsBase DefaultSetting
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public virtual bool Enabled
	{
		 get { } //Length: 27
		 set { } //Length: 31
	}

	public int GpuImpact
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		internal set { } //Length: 4
	}

	public bool IsMaxLevel
	{
		 get { } //Length: 39
	}

	public virtual float MaxBound
	{
		 get { } //Length: 28
		 set { } //Length: 40
	}

	public virtual int MaxLevel
	{
		 get { } //Length: 26
		 set { } //Length: 31
	}

	public virtual float MinBound
	{
		 get { } //Length: 28
		 set { } //Length: 40
	}

	public virtual string Name
	{
		 get { } //Length: 27
		 set { } //Length: 82
	}

	public bool NotLeveled
	{
		 get { } //Length: 8
	}

	public int OverrideLevel
	{
		 get { } //Length: 4
		 set { } //Length: 96
	}

	public virtual float Scale
	{
		 get { } //Length: 28
		 set { } //Length: 40
	}

	public virtual ScalerTarget Target
	{
		 get { } //Length: 26
		 set { } //Length: 31
	}

	public virtual ScalerVisualImpact VisualImpact
	{
		 get { } //Length: 26
		 set { } //Length: 31
	}

	protected AdaptivePerformanceScaler() { }

	internal void Activate() { }

	public void ApplyDefaultSetting(AdaptivePerformanceScalerSettingsBase defaultSetting) { }

	protected virtual void Awake() { }

	public int CalculateCost() { }

	internal void Deactivate() { }

	internal void DecreaseLevel() { }

	internal void EnableScaler() { }

	[CompilerGenerated]
	public int get_CpuImpact() { }

	[CompilerGenerated]
	public int get_CurrentLevel() { }

	public AdaptivePerformanceScalerSettingsBase get_DefaultSetting() { }

	public virtual bool get_Enabled() { }

	[CompilerGenerated]
	public int get_GpuImpact() { }

	public bool get_IsMaxLevel() { }

	public virtual float get_MaxBound() { }

	public virtual int get_MaxLevel() { }

	public virtual float get_MinBound() { }

	public virtual string get_Name() { }

	public bool get_NotLeveled() { }

	public int get_OverrideLevel() { }

	public virtual float get_Scale() { }

	public virtual ScalerTarget get_Target() { }

	public virtual ScalerVisualImpact get_VisualImpact() { }

	internal void IncreaseLevel() { }

	internal void InitializeScaler() { }

	private void OnDisable() { }

	protected virtual void OnDisabled() { }

	private void OnEnable() { }

	protected virtual void OnEnabled() { }

	protected virtual void OnLevel() { }

	protected virtual void OnLevelDecrease() { }

	protected virtual void OnLevelIncrease() { }

	internal void RemoveScaler() { }

	protected bool ScaleChanged() { }

	[CompilerGenerated]
	internal void set_CpuImpact(int value) { }

	[CompilerGenerated]
	private void set_CurrentLevel(int value) { }

	public void set_DefaultSetting(AdaptivePerformanceScalerSettingsBase value) { }

	public virtual void set_Enabled(bool value) { }

	[CompilerGenerated]
	internal void set_GpuImpact(int value) { }

	public virtual void set_MaxBound(float value) { }

	public virtual void set_MaxLevel(int value) { }

	public virtual void set_MinBound(float value) { }

	public virtual void set_Name(string value) { }

	public void set_OverrideLevel(int value) { }

	public virtual void set_Scale(float value) { }

	public virtual void set_Target(ScalerTarget value) { }

	public virtual void set_VisualImpact(ScalerVisualImpact value) { }

}
