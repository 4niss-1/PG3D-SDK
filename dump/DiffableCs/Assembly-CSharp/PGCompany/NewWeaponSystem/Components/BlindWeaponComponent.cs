namespace PGCompany.NewWeaponSystem.Components;

[DisallowMultipleComponent]
public sealed class BlindWeaponComponent : WeaponComponent
{
	[Header("Blind Effect")]
	[SerializeField]
	[Tooltip("Which Player_move_c.PlayerEffect to send to the victim (e.g. blindBrownSand).")]
	private 丐丆丙万专丞丕丄世 blindEffect; //Field offset: 0x58
	[SerializeField]
	[Tooltip("How long the blind effect lasts on the victim, in seconds.")]
	private float isBlindEffectTime; //Field offset: 0x5C

	internal 丐丆丙万专丞丕丄世 业丛丈专丌丘万丗丘
	{
		internal get { } //Length: 4
	}

	public float 丟世丗丕丐业丌万丟
	{
		 get { } //Length: 6
	}

	public BlindWeaponComponent() { }

	public float get_IsBlindEffectTime() { }

	internal 丐丆丙万专丞丕丄世 丏丙丟丒与且丗世三() { }

	internal void 丛丈上丁丗丗丑万上(GameObject 丗丛与丝丂丟业上丗, string 丕丘专丝万丟丂丐丟, float 丘丈与丝丟丛与三丝, PixelView 丗丂与丅下丙丂丕丕) { }

}
