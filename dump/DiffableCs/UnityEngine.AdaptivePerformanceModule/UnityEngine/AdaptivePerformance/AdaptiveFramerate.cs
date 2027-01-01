namespace UnityEngine.AdaptivePerformance;

public class AdaptiveFramerate : AdaptivePerformanceScaler
{
	private int m_DefaultFPS; //Field offset: 0x40
	private int m_FirstTimeStart; //Field offset: 0x44

	public AdaptiveFramerate() { }

	protected override void Awake() { }

	protected override void OnDisabled() { }

	protected override void OnEnabled() { }

	protected override void OnLevelDecrease() { }

	protected override void OnLevelIncrease() { }

}
