//Type is in global namespace

public class WeaponAnimParticleEffects : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<WeaponAnimEffectData, bool> <>9__17_0; //Field offset: 0x8
		public static Action<GameObject> <>9__20_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool 与七丙世丐丟丛业万(WeaponAnimEffectData e) { }

		internal void 世丏丝专且丁丅丅丒(GameObject x) { }

	}

	[CompilerGenerated]
	private sealed class 丌三丌万且世丟上丒
	{
		public WeaponAnimEffectData effectData; //Field offset: 0x10
		public AnimationClip animationClip; //Field offset: 0x18

		public 丌三丌万且世丟上丒() { }

		internal bool 下丁丝七不丘丗丕丑(AnimationEvent e) { }

		internal bool 丙丏丐丑丈丙丁丄业(AnimationEvent e) { }

	}

	[SerializeField]
	[三且丅丄专丈且丂丂]
	private WeaponAnimEffectData _currentEffect; //Field offset: 0x20
	[CompilerGenerated]
	private bool <万丙丗业专世一丏丑>k__BackingField; //Field offset: 0x28
	private List<GameObject> 丘丁丆丏世七丏且丑; //Field offset: 0x30
	private bool 且与丏丆丌丛丒丐东; //Field offset: 0x38
	private bool 丅丌专丙丂丌专业一; //Field offset: 0x39
	[SerializeField]
	[三且丅丄专丈且丂丂]
	private string _lastFinishedAnimationName; //Field offset: 0x40
	[SerializeField]
	[三且丅丄专丈且丂丂]
	private string _lastStartedAnimationName; //Field offset: 0x48
	public WeaponAnimEffectData[] effects; //Field offset: 0x50

	public bool 上不丏上业丁丗专丏
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	private List<GameObject> 东丁丂丆七不东下一
	{
		 get { } //Length: 436
	}

	public WeaponAnimParticleEffects() { }

	public void ActivateDefaultEffect() { }

	public void DisableEffectForAnimation(string 丐丅丝丈不丑与丝丗) { }

	[CompilerGenerated]
	public bool get_DisableAllEffects() { }

	public List<GameObject> GetListAnimEffects() { }

	private void OnAnimationFinished(string animationName) { }

	private void OnEnable() { }

	private void OnStartAnimEffects(string animationName) { }

	[CompilerGenerated]
	public void set_DisableAllEffects(bool 丁丗世下七丒丑丏丒) { }

	private void Start() { }

	private List<GameObject> 丄丟三且丗丟丒万专() { }

	private WeaponAnimEffectData 三丛丗丘丐专上三与(string 丁与丈丝丕世三丕丈) { }

	private void 丌丁与丝丛丅丐且丗() { }

	private bool 不丗且丗丞东业不东(string 丁与丈丝丕世三丕丈) { }

	private void 丒丒丝丕丝丕丂七丙(WeaponAnimEffectData 上丁丒世丈丌丘丝丁, bool 业专丅专丂丙丘丁丐) { }

	internal void 丗丄丁丈三丞丏丑丁(string 丐丅丝丈不丑与丝丗, bool 丁丒与丏七七丛下丝) { }

	private void 丙丈且丌丞下丕丌与(WeaponAnimEffectData 上丁丒世丈丌丘丝丁) { }

	private string 丟一丏丕丟东丕丆丂() { }

}
