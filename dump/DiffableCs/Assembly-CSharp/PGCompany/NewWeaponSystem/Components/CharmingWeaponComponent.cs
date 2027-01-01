namespace PGCompany.NewWeaponSystem.Components;

[DisallowMultipleComponent]
public sealed class CharmingWeaponComponent : WeaponComponent
{
	[Header("Charm Effect")]
	[SerializeField]
	[Tooltip("How long the charm lasts on the victim, in seconds.")]
	private float charmTime; //Field offset: 0x58
	[SerializeField]
	[Tooltip("Charm-strength multiplier. Pass-through into AdvancedEffects / PlayerEffectRPC.")]
	private float charmMultiplier; //Field offset: 0x5C

	public float 万七业一东三与一且
	{
		 get { } //Length: 6
	}

	public float 业上下与丂丄一丝丄
	{
		 get { } //Length: 6
	}

	public CharmingWeaponComponent() { }

	public float get_CharmMultiplier() { }

	public float get_CharmTime() { }

	internal void 且丐且下丒一与丞丆(GameObject 世丐不世不东万丘丈, string 东与丑三丅丘业世东, float 丘丝丘三丘丒丄业上, PixelView 丁且丗下业与丄丅专) { }

	private bool 世且不丕且且业丐丞(GameObject 世丐不世不东万丘丈, string 东与丑三丅丘业世东, float 丐业丁丞不丕且与七, float 丅丝丘东丕丆东与下, PixelView 丁且丗下业与丄丅专) { }

}
