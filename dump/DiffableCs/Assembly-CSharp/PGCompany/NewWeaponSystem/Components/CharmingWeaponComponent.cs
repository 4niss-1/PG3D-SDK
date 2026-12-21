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

	public float 万一业七上三世丑丙
	{
		 get { } //Length: 6
	}

	public float 且丆三丑丟丛丐不世
	{
		 get { } //Length: 6
	}

	public CharmingWeaponComponent() { }

	public float get_CharmMultiplier() { }

	public float get_CharmTime() { }

	internal void 一丏丌丑丘世丌万与(GameObject 丗丛与丝丂丟业上丗, string 丕丘专丝万丟丂丐丟, float 丘丈与丝丟丛与三丝, PixelView 丗丂与丅下丙丂丕丕) { }

	private bool 丄丐丌与东且丂不丟(GameObject 丗丛与丝丂丟业上丗, string 丕丘专丝万丟丂丐丟, float 丄且丙丐上丞丅且丅, float 丛丂丏与上丛丟丒丐, PixelView 丗丂与丅下丙丂丕丕) { }

}
