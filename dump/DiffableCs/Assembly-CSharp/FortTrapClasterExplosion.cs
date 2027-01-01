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

	public override void StartDeactivate() { }

	private void 丐丌丗不丘且丐丗丘(Vector3 丄丛丙丐丁与丙专万) { }

	private void 专丗丄丕东丐上一丈() { }

}
