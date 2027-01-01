namespace UnityEngine.Rendering;

public class DebugDisplaySettingsStats`1 : IDebugDisplaySettingsData, IDebugDisplaySettingsQuery
{
	[DisplayInfo(name = "Display Stats", order = -2147483648)]
	private class StatsPanel : DebugDisplaySettingsPanel
	{
		private readonly DebugDisplaySettingsStats<TProfileId> m_Data; //Field offset: 0x0

		public override Flags Flags
		{
			 get { } //Length: 6
		}

		public StatsPanel(DebugDisplaySettingsStats<TProfileId> displaySettingsStats) { }

		public override void Dispose() { }

		public override Flags get_Flags() { }

	}

	[CompilerGenerated]
	private readonly DebugDisplayStats<TProfileId> <debugDisplayStats>k__BackingField; //Field offset: 0x0

	public bool AreAnySettingsActive
	{
		 get { } //Length: 3
	}

	public DebugDisplayStats<TProfileId> debugDisplayStats
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public DebugDisplaySettingsStats`1(DebugDisplayStats<TProfileId> debugDisplayStats) { }

	public IDebugDisplaySettingsPanelDisposable CreatePanel() { }

	public bool get_AreAnySettingsActive() { }

	[CompilerGenerated]
	public DebugDisplayStats<TProfileId> get_debugDisplayStats() { }

}
