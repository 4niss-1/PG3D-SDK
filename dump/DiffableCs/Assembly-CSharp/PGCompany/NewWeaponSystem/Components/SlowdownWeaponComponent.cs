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

	public float 三下一下丄丘丒丈丆
	{
		 get { } //Length: 6
	}

	public float 丒七丂三丕丘丁丂三
	{
		 get { } //Length: 6
	}

	public int 且丐不与与丂丄丂下
	{
		 get { } //Length: 4
	}

	public bool 世丒丗丄不世不丐丙
	{
		 get { } //Length: 5
	}

	public SlowdownWeaponComponent() { }

	public bool get_IsSlowdownStack() { }

	public int get_MaxStack() { }

	public float get_SlowdownCoeff() { }

	public float get_SlowdownTime() { }

	internal void 丏不丛丅丈下专丄丕(Player_move_c 丒三一万七丄丘丁丁, 丙丁丒丆万丕丝丕丞 世一丆世丑丁丝丘丑, float 丘丝丘三丘丒丄业上) { }

}
