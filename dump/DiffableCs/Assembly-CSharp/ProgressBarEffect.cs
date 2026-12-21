//Type is in global namespace

public class ProgressBarEffect : MonoBehaviour
{
	[Header("Progress Bar Settings")]
	public Transform minPosition; //Field offset: 0x20
	public Transform maxPosition; //Field offset: 0x28
	public float testVal; //Field offset: 0x30
	public float testValmax; //Field offset: 0x34
	public HealthBarByMeshRenderer HealthBarByMeshRenderer; //Field offset: 0x38
	[Header("Particle System Reference")]
	public ParticleSystem particleSystem; //Field offset: 0x40
	public float currentMax; //Field offset: 0x48

	public ProgressBarEffect() { }

	public void EmitDamageChunk(float 丞七丄下丛丅丒专丄) { }

	public void EmitDamageChunk(float 东丛丝业丟丅丟专三, float 不丄丑丆丛丟业东与) { }

	private void Start() { }

	[ContextMenu("test")]
	public void TestEmit() { }

}
