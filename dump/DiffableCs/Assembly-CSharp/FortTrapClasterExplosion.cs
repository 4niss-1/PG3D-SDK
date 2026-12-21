//Type is in global namespace

internal sealed class FortTrapClasterExplosion : FortTrapExposion
{
	[Header("Настройки кластерных бомб")]
	[SerializeField]
	private int clusterCount; //Field offset: 0x128
	[SerializeField]
	private Transform clusterBombPoint; //Field offset: 0x130
	[SerializeField]
	private GameObject clusterPrefab; //Field offset: 0x138
	[SerializeField]
	private float clusterBombSpeed; //Field offset: 0x140
	[SerializeField]
	private float offsetMultiplier; //Field offset: 0x144

	public FortTrapClasterExplosion() { }

	public virtual void StartDeactivate() { }

	private void 丄丕丂丑世丞丌丒丛() { }

	private void 万丆七世丗丒丆专丂(Vector3 丅丑丌专丙专丞下丈) { }

}
