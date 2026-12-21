namespace PGCompany.NewWeaponSystem.Components;

[DisallowMultipleComponent]
public sealed class SlowdownWeaponComponent : WeaponComponent
{
	[Header("Slowdown")]
	[Range(0.01, 10)]
	[SerializeField]
	[Tooltip("Slowdown speed multiplier in [0.01..10]. <1 slows, >1 actually speeds up.")]
	private float slowdownCoeff; //Field offset: 0x58
	[SerializeField]
	[Tooltip("How long the slowdown lasts, in seconds.")]
	private float slowdownTime; //Field offset: 0x5C
	[SerializeField]
	[Tooltip("If ON, each hit pushes a new stack onto the victim (up to MaxStack) instead of overwriting the previous slow.")]
	private bool isSlowdownStack; //Field offset: 0x60
	[SerializeField]
	[Tooltip("Maximum number of stacked slowdown applications when IsSlowdownStack is ON.")]
	private int maxStack; //Field offset: 0x64

	public float 一丞丕丈丙丄丘丂丂
	{
		 get { } //Length: 6
	}

	public float 丌丕上丙丙不且丟下
	{
		 get { } //Length: 6
	}

	public int 东丑丛一专丘丘与业
	{
		 get { } //Length: 4
	}

	public bool 东世丌下丝丕丁一下
	{
		 get { } //Length: 5
	}

	public SlowdownWeaponComponent() { }

	public bool get_IsSlowdownStack() { }

	public int get_MaxStack() { }

	public float get_SlowdownCoeff() { }

	public float get_SlowdownTime() { }

	internal void 丆丗丛上丝丆丞下丅(Player_move_c 七世一丛一丄丞丂丏, 专东与丐丛丈丌丏丙 丈丑丙业上丘丗七万, float 丘丈与丝丟丛与三丝) { }

}
