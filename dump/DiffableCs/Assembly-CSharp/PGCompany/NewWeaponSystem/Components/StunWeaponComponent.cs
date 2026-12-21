namespace PGCompany.NewWeaponSystem.Components;

[DisallowMultipleComponent]
public sealed class StunWeaponComponent : WeaponComponent
{
	[Header("Stun AOE")]
	[SerializeField]
	[Tooltip("Radius around the hit point in which targets get slowed.")]
	private float stunRadius; //Field offset: 0x58
	[SerializeField]
	[Tooltip("How long the slowdown lasts, in seconds.")]
	private float stunTime; //Field offset: 0x5C
	[Range(0.01, 10)]
	[SerializeField]
	[Tooltip("Slowdown speed multiplier. <1 slows, >1 speeds up.")]
	private float stunCoeff; //Field offset: 0x60

	public float 下丅丞丝丄下专与丑
	{
		 get { } //Length: 6
	}

	public float 与丙三一丅丛不不不
	{
		 get { } //Length: 6
	}

	public float 丛与丙丁丌丙丑丆丂
	{
		 get { } //Length: 6
	}

	public StunWeaponComponent() { }

	public float get_StunCoeff() { }

	public float get_StunRadius() { }

	public float get_StunTime() { }

	private void 下丟专丕万丁下丅丘(专东与丐丛丈丌丏丙 丈丑丙业上丘丗七万) { }

	internal void 专丝丒丁专丑丞丛丝(Vector3 丑丌丙世丝丐世上丄) { }

}
