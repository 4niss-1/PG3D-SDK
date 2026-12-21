//Type is in global namespace

internal sealed class FortTrapBarrel : FortTrap
{
	[SerializeField]
	private 万丅上丏丈世丙丝丗 _poisenType; //Field offset: 0xF8
	[SerializeField]
	private float _percentDamage; //Field offset: 0xFC
	[SerializeField]
	private int _ticks; //Field offset: 0x100
	[SerializeField]
	private string _nameExplosion; //Field offset: 0x108

	public FortTrapBarrel() { }

	public virtual void DetectedTarget() { }

	public virtual bool IsEnemyTo(Player_move_c 且丈丂下万专丆丅丅) { }

	public virtual void StartDeactivate() { }

	private void 不丂丙丁丐丁丛丅一() { }

	internal virtual void 丒丙丝上世丟丙丏丑(byte 丅丐丝与一丌丛丑丒, BaseEquipmentController 丕丌七丞下丙丞丅丐) { }

	private void 丘丝丁丁丐三七业丑() { }

	private void 丝丅丆丆丁丅丈丞丙() { }

}
