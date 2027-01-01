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
	private 丈且丙丄下世丄世七 _typeDead; //Field offset: 0x10C
	[SerializeField]
	private float _poisonDamageMultipier; //Field offset: 0x110
	[SerializeField]
	private float _poisonHitsDelay; //Field offset: 0x114
	[SerializeField]
	private string _nameExplosion; //Field offset: 0x118
	private List<Transform> 不丛东丌丞丞丕丕且; //Field offset: 0x120

	public FortTrapExposion() { }

	public override void DetectedTarget() { }

	public override void StartDeactivate() { }

	private void 七下丂三丒丌丑丄丕() { }

	private void 丑且不上七与丗一丈(丙丁丒丆万丕丝丕丞 世一丆世丑丁丝丘丑) { }

	private void 业丂丘与不万专万不(Vector3 丘丘丒下且七下丄丁) { }

	internal override void 丝丐丙丆丁业丗丟世(byte 不丟丏丑丆丄丝丛丑, BaseEquipmentController 丈业丁丄业业上一万) { }

}
