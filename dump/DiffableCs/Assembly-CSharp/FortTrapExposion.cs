//Type is in global namespace

internal class FortTrapExposion : FortTrap
{
	[Header("Slow Settings")]
	[SerializeField]
	private bool _slowTarget; //Field offset: 0xF8
	[Header("Настройки поствзрыва")]
	public GameObject objectAfterDestroy; //Field offset: 0x100
	public float objectAfterDestroyLifetime; //Field offset: 0x108
	[Header("Настройки эффектов")]
	[SerializeField]
	private 世丆业三下丟一丙丈 _typeDead; //Field offset: 0x10C
	[SerializeField]
	private float _poisonDamageMultipier; //Field offset: 0x110
	[SerializeField]
	private float _poisonHitsDelay; //Field offset: 0x114
	[SerializeField]
	private string _nameExplosion; //Field offset: 0x118
	private List<Transform> 七丒丙丒下丐三专丙; //Field offset: 0x120

	public FortTrapExposion() { }

	public virtual void DetectedTarget() { }

	public virtual void StartDeactivate() { }

	internal virtual void 丒丙丝上世丟丙丏丑(byte 丅丐丝与一丌丛丑丒, BaseEquipmentController 丕丌七丞下丙丞丅丐) { }

	private void 丗业万丑丅七上一丕(专东与丐丛丈丌丏丙 丈丑丙业上丘丗七万) { }

	private void 业丒丈业丐丙丅丑丙(Vector3 七万丁丞丒丒丘丛万) { }

	private void 丝丅丆丆丁丅丈丞丙() { }

}
