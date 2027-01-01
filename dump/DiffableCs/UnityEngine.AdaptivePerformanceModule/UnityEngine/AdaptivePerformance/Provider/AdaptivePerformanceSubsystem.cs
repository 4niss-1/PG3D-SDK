namespace UnityEngine.AdaptivePerformance.Provider;

public class AdaptivePerformanceSubsystem
{
	public abstract class APProvider
	{
		protected bool m_Running; //Field offset: 0x18

		public abstract IApplicationLifecycle ApplicationLifecycle
		{
			 get { } //Length: 0
		}

		public abstract Feature Capabilities
		{
			 get { } //Length: 0
			 set { } //Length: 0
		}

		public abstract bool Initialized
		{
			 get { } //Length: 0
			 set { } //Length: 0
		}

		public abstract IDevicePerformanceLevelControl PerformanceLevelControl
		{
			 get { } //Length: 0
		}

		public virtual string Stats
		{
			 get { } //Length: 44
		}

		public abstract Version Version
		{
			 get { } //Length: 0
		}

		protected APProvider() { }

		public abstract IApplicationLifecycle get_ApplicationLifecycle() { }

		public abstract Feature get_Capabilities() { }

		public abstract bool get_Initialized() { }

		public abstract IDevicePerformanceLevelControl get_PerformanceLevelControl() { }

		public virtual string get_Stats() { }

		public abstract Version get_Version() { }

		public abstract void set_Capabilities(Feature value) { }

		public abstract void set_Initialized(bool value) { }

		public abstract PerformanceDataRecord Update() { }

	}


	public override IApplicationLifecycle ApplicationLifecycle
	{
		 get { } //Length: 76
	}

	public override Feature Capabilities
	{
		 get { } //Length: 76
	}

	public override bool Initialized
	{
		 get { } //Length: 76
	}

	public override IDevicePerformanceLevelControl PerformanceLevelControl
	{
		 get { } //Length: 76
	}

	public override string Stats
	{
		 get { } //Length: 76
	}

	public override Version Version
	{
		 get { } //Length: 76
	}

	public AdaptivePerformanceSubsystem() { }

	public override IApplicationLifecycle get_ApplicationLifecycle() { }

	public override Feature get_Capabilities() { }

	public override bool get_Initialized() { }

	public override IDevicePerformanceLevelControl get_PerformanceLevelControl() { }

	public override string get_Stats() { }

	public override Version get_Version() { }

	public override PerformanceDataRecord Update() { }

}
