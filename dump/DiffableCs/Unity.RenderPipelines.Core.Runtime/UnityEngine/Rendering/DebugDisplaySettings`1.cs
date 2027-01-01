namespace UnityEngine.Rendering;

public abstract class DebugDisplaySettings`1 : IDebugDisplaySettings
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c<T> <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal T <.cctor>b__17_0() { }

	}

	private class IDebugDisplaySettingsDataComparer : IEqualityComparer<IDebugDisplaySettingsData>
	{

		public IDebugDisplaySettingsDataComparer() { }

		public bool Equals(IDebugDisplaySettingsData x, IDebugDisplaySettingsData y) { }

		public int GetHashCode(IDebugDisplaySettingsData obj) { }

	}

	private static readonly Lazy<T> s_Instance; //Field offset: 0x0
	protected readonly HashSet<IDebugDisplaySettingsData> m_Settings; //Field offset: 0x0

	public virtual bool AreAnySettingsActive
	{
		 get { } //Length: 317
	}

	public static T Instance
	{
		 get { } //Length: 368
	}

	public virtual bool IsLightingActive
	{
		 get { } //Length: 463
	}

	public virtual bool IsPostProcessingAllowed
	{
		 get { } //Length: 462
	}

	private static DebugDisplaySettings`1() { }

	protected DebugDisplaySettings`1() { }

	protected TData Add(TData newData) { }

	public void ForEach(Action<IDebugDisplaySettingsData> onExecute) { }

	public virtual bool get_AreAnySettingsActive() { }

	public static T get_Instance() { }

	public virtual bool get_IsLightingActive() { }

	public virtual bool get_IsPostProcessingAllowed() { }

	public virtual void Reset() { }

	public virtual bool TryGetScreenClearColor(ref Color color) { }

	private IDebugDisplaySettingsData UnityEngine.Rendering.IDebugDisplaySettings.Add(IDebugDisplaySettingsData newData) { }

}
