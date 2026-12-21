namespace RilisoftBot;

internal class MeleeBot : BaseBot, 丝三万世业丏丂丐丝, 丙丟不专业丑丝丞丐
{
	private float 丌丐业丙丛丞丙世丗; //Field offset: 0x328
	[Header("Melee damage settings")]
	public float timeToTakeDamage; //Field offset: 0x32C

	public override float 丁丅丈三七丘专丝丁
	{
		 get { } //Length: 9
		 set { } //Length: 9
	}

	public MeleeBot() { }

	public virtual bool CheckEnemyInAttackZone(float 下丆七丙不专七丗业) { }

	public float CheckTimeToTakeDamage() { }

	public override float get_p_timeToTakeDamage() { }

	public override void set_p_timeToTakeDamage(float 丒丂丐丘丂三丅丐丕) { }

	protected virtual void 丒丙丝上世丟丙丏丑() { }

}
