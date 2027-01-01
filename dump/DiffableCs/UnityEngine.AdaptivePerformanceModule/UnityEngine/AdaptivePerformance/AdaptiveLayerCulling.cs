namespace UnityEngine.AdaptivePerformance;

public class AdaptiveLayerCulling : AdaptivePerformanceScaler
{
	private float[] m_defaultDistances; //Field offset: 0x40
	private float[] m_scaledDistances; //Field offset: 0x48
	private bool init; //Field offset: 0x50
	private Camera m_cachedCamera; //Field offset: 0x58

	public AdaptiveLayerCulling() { }

	private void AsignDefaultValues() { }

	protected override void Awake() { }

	protected override void OnDisabled() { }

	protected override void OnEnabled() { }

	protected override void OnLevel() { }

}
