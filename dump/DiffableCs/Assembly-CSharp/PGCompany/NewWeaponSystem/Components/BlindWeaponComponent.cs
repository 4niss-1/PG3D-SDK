namespace PGCompany.NewWeaponSystem.Components;

[DisallowMultipleComponent]
public sealed class BlindWeaponComponent : WeaponComponent
{
	[Header("Blind Effect")]
	[SerializeField]
	[Tooltip("Which Player_move_c.PlayerEffect to send to the victim (e.g. blindBrownSand).")]
	private 丆丏丙与业上专与丒 blindEffect; //Field offset: 0x58
	[SerializeField]
	[Tooltip("How long the blind effect lasts on the victim, in seconds.")]
	private float isBlindEffectTime; //Field offset: 0x5C

	internal 丆丏丙与业上专与丒 丅丌上世丗上丆丌丘
	{
		 get { } //Length: 4
	}

	public float 业丅丒东丏丌业丐东
	{
		 get { } //Length: 6
	}

	public BlindWeaponComponent() { }

	public float get_IsBlindEffectTime() { }

	internal void 丆一七丟专下丌丆丛(GameObject 世丐不世不东万丘丈, string 东与丑三丅丘业世东, float 丘丝丘三丘丒丄业上, PixelView 丁且丗下业与丄丅专) { }

	internal 丆丏丙与业上专与丒 上世下万与下丕万丑() { }

}
