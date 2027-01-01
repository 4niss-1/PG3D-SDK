namespace UnityEngine.AdaptivePerformance.Basic;

internal class BasicAdaptivePerformanceSubsystem : AdaptivePerformanceSubsystem
{
	internal class BasicProvider : APProvider, IApplicationLifecycle, IDevicePerformanceLevelControl
	{
		private PerformanceDataRecord m_UpdatedPerfRecord; //Field offset: 0x20
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		private bool <Initialized>k__BackingField; //Field offset: 0x5C
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		private Feature <Capabilities>k__BackingField; //Field offset: 0x60

		public override IApplicationLifecycle ApplicationLifecycle
		{
			 get { } //Length: 4
		}

		public override Feature Capabilities
		{
			[CompilerGenerated]
			 get { } //Length: 4
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public override bool Initialized
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public int MaxCpuPerformanceLevel
		{
			 get { } //Length: 8
		}

		public int MaxGpuPerformanceLevel
		{
			 get { } //Length: 8
		}

		public override IDevicePerformanceLevelControl PerformanceLevelControl
		{
			 get { } //Length: 4
		}

		public override string Stats
		{
			 get { } //Length: 44
		}

		public override Version Version
		{
			 get { } //Length: 168
		}

		public BasicProvider() { }

		public void ApplicationPause() { }

		public void ApplicationResume() { }

		public override void Destroy() { }

		public bool EnableCpuBoost() { }

		public bool EnableGpuBoost() { }

		public override IApplicationLifecycle get_ApplicationLifecycle() { }

		[CompilerGenerated]
		public override Feature get_Capabilities() { }

		[CompilerGenerated]
		public override bool get_Initialized() { }

		public int get_MaxCpuPerformanceLevel() { }

		public int get_MaxGpuPerformanceLevel() { }

		public override IDevicePerformanceLevelControl get_PerformanceLevelControl() { }

		public override string get_Stats() { }

		public override Version get_Version() { }

		[CompilerGenerated]
		public override void set_Capabilities(Feature value) { }

		[CompilerGenerated]
		public override void set_Initialized(bool value) { }

		public bool SetPerformanceLevel(ref int cpuLevel, ref int gpuLevel) { }

		public override void Stop() { }

		public override PerformanceDataRecord Update() { }

	}


	public BasicAdaptivePerformanceSubsystem() { }

}
