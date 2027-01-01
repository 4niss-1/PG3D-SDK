//Type is in global namespace

internal sealed class ExtractionMultiplicatorUpgradeFillEffect : PGBehaviour
{
	public enum 丒丆丏丗与丏三丞丐
	{
		Damage = 0,
		Health = 1,
		Wanted = 2,
	}

	public GameObject stateActive; //Field offset: 0x50
	public GameObject stateInactive; //Field offset: 0x58
	public UITexture[] effectIcon; //Field offset: 0x60
	public Texture iconExtractionEffectDamage; //Field offset: 0x68
	public Texture iconExtractionEffectHealth; //Field offset: 0x70
	public Texture iconExtractionEffectWanted; //Field offset: 0x78

	public ExtractionMultiplicatorUpgradeFillEffect() { }

	public void SetEffectIcon(丒丆丏丗与丏三丞丐 丕丙下丕丈世丒丒丑) { }

	public void SetState(bool 业丙丙世丙且丐不下) { }

}
