namespace PGCompany.NewWeaponSystem.Components;

[DisallowMultipleComponent]
public sealed class BreakoutWeaponComponent : WeaponComponent
{
	[Header("Breakout")]
	[SerializeField]
	[Tooltip("Super-breakout mode — pierces every target on the ray (getAll = true), uses the authored TypeHole instead of the default Standart hole.")]
	private bool isSuperBreakout; //Field offset: 0x58
	[SerializeField]
	[Tooltip("Hole effect drawn at the obstacle when super-breakout finally hits something solid.")]
	private 丘下丞丞一一丈丒丟 typeHole; //Field offset: 0x5C

	public bool 丏丐业下丝丗万三丕
	{
		 get { } //Length: 5
	}

	public 丘下丞丞一一丈丒丟 丘下丞丞一一丈丒丟
	{
		 get { } //Length: 4
	}

	public BreakoutWeaponComponent() { }

	public bool get_IsSuperBreakout() { }

	public 丘下丞丞一一丈丒丟 get_TypeHole() { }

	public 丘下丞丞一一丈丒丟 ResolveObstacleHole() { }

}
