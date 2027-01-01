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

	public float 丑且丐丆东万丙不世
	{
		 get { } //Length: 6
	}

	public float 丕丕丁丐丟丏世丄丗
	{
		 get { } //Length: 6
	}

	public float 丛世与下丟丌世丆丐
	{
		 get { } //Length: 6
	}

	public StunWeaponComponent() { }

	public float get_StunCoeff() { }

	public float get_StunRadius() { }

	public float get_StunTime() { }

	internal void 丅丙丌下七丝丘丄丒(Vector3 丅丕三丑与与下七丒) { }

	private void 丞丛丁丞三丑下丑业(丙丁丒丆万丕丝丕丞 世一丆世丑丁丝丘丑) { }

}
