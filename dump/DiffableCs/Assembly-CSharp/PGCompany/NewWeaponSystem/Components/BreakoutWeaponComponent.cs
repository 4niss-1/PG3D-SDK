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
	private 丛丕丛丙丘下丞万专 typeHole; //Field offset: 0x5C

	public bool 不丕一业丙丒丈下丒
	{
		 get { } //Length: 5
	}

	public 丛丕丛丙丘下丞万专 丛丕丛丙丘下丞万专
	{
		 get { } //Length: 4
	}

	public BreakoutWeaponComponent() { }

	public bool get_IsSuperBreakout() { }

	public 丛丕丛丙丘下丞万专 get_TypeHole() { }

	public 丛丕丛丙丘下丞万专 ResolveObstacleHole() { }

}
