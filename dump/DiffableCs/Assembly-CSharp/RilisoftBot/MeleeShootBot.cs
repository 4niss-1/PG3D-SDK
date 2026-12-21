namespace RilisoftBot;

internal sealed class MeleeShootBot : ShootingBot
{
	internal enum 丙一丅丄丄业丛丌丁 : int
	{
		MeleeAndShoot = 0,
		MeleeAndShootAtTime = 1,
	}

	private string 万丄丟丐丒世丙业丅; //Field offset: 0x3D0
	[Header("Attack settings")]
	public 丙一丅丄丄业丛丌丁 attackType; //Field offset: 0x3D8
	private bool 丅丒世丕丈丌丈不丛; //Field offset: 0x3DC
	private bool 丛一且一丕丝丁丏丗; //Field offset: 0x3DD
	public float maxTimeToShoot; //Field offset: 0x3E0
	[Header("Melee damage settings")]
	public float meleeAttackDetect; //Field offset: 0x3E4
	public float meleeAttackDistance; //Field offset: 0x3E8
	public float meleeDamagePerHit; //Field offset: 0x3EC
	public float minTimeToShoot; //Field offset: 0x3F0
	private float 丗专丟上丂丑丅丂丝; //Field offset: 0x3F4
	private bool 业与与丛丁丆丝丂丕; //Field offset: 0x3F8

	public MeleeShootBot() { }

	public virtual bool CheckEnemyInAttackZone(float 下丆七丙不专七丗业) { }

	public virtual void DelayShootAfterEvent(float 与业业丛丙三丏七丟) { }

	private void 丁丅丛世上丝丙丕专(GameObject 丗丛与丝丂丟业上丗) { }

	protected virtual void 与专丙世丈丒丟东丝() { }

	protected virtual void 丒丂丑专丝丛三东东(GameObject 丗丛与丝丂丟业上丗, bool 丒专丕三专丏丒万一 = false, float 七丄东丅万专万丛丏 = 0, float 三下丅丑三丏丞三一 = 2, float 丙丏丕丏七万专下丒 = 10) { }

	protected virtual void 丒丙丝上世丟丙丏丑() { }

	private string 专东丄丈丐一上东丗() { }

}
