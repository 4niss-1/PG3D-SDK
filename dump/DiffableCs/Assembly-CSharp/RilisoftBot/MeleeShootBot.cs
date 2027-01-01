namespace RilisoftBot;

internal sealed class MeleeShootBot : ShootingBot
{
	public enum 丘不与丘丟丕丆丁七
	{
		MeleeAndShoot = 0,
		MeleeAndShootAtTime = 1,
	}

	private string 东丗万东且业丌三丐; //Field offset: 0x3D0
	[Header("Attack settings")]
	public 丘不与丘丟丕丆丁七 attackType; //Field offset: 0x3D8
	private bool 东世丄丆丝丘且不万; //Field offset: 0x3DC
	private bool 丗东丁七下丏丛一专; //Field offset: 0x3DD
	public float maxTimeToShoot; //Field offset: 0x3E0
	[Header("Melee damage settings")]
	public float meleeAttackDetect; //Field offset: 0x3E4
	public float meleeAttackDistance; //Field offset: 0x3E8
	public float meleeDamagePerHit; //Field offset: 0x3EC
	public float minTimeToShoot; //Field offset: 0x3F0
	private float 丘丞丙丑丌东丕丟万; //Field offset: 0x3F4
	private bool 上下丙下丌丗三丂丝; //Field offset: 0x3F8

	public MeleeShootBot() { }

	public override bool CheckEnemyInAttackZone(float 七丒丕丙七丁丈上丈) { }

	public override void DelayShootAfterEvent(float 上业与丏业下七丅万) { }

	private void 丈丘东丞专丅丛丟丆(GameObject 世丐不世不东万丘丈) { }

	private string 上丐且下丅上丘丌丄() { }

	protected override void 丐丄丟三丂丏丘业与(GameObject 世丐不世不东万丘丈, bool 丒丙丏一丐丟丟丆丝 = false, float 丏丏丑下世专上不丛 = 0, float 三丗丐丐丗一丗丂三 = 2, float 丏与一一丆丂世丐且 = 10) { }

	protected override void 东与下丁三东丞且上() { }

	protected override void 丝丐丙丆丁业丗丟世() { }

}
