//Type is in global namespace

public class WeaponAnimParticleEffects : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<WeaponAnimEffectData, Boolean> <>9__17_0; //Field offset: 0x8
		public static Action<GameObject> <>9__20_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool 三丌丗丌三丅且丏上(WeaponAnimEffectData e) { }

		internal void 丘丛丙丗丆丕丆丐丙(GameObject x) { }

	}

	[CompilerGenerated]
	private sealed class 丑世丒丂丈丝丝东丐
	{
		public WeaponAnimEffectData effectData; //Field offset: 0x10
		public AnimationClip animationClip; //Field offset: 0x18

		public 丑世丒丂丈丝丝东丐() { }

		internal bool 丅业专丅丑丌世丐丗(AnimationEvent e) { }

		internal bool 上丝丆丙不丛丝丕丄(AnimationEvent e) { }

	}

	[SerializeField]
	[丟世世三下一七丆丄]
	private WeaponAnimEffectData _currentEffect; //Field offset: 0x20
	[CompilerGenerated]
	private bool <七与丟上丁丄丑与丙>k__BackingField; //Field offset: 0x28
	private List<GameObject> 丒丅东丕丕世万丈丐; //Field offset: 0x30
	private bool 万丙且丂丏丈下一且; //Field offset: 0x38
	private bool 七丈丌丘与丁七丅业; //Field offset: 0x39
	[SerializeField]
	[丟世世三下一七丆丄]
	private string _lastFinishedAnimationName; //Field offset: 0x40
	[SerializeField]
	[丟世世三下一七丆丄]
	private string _lastStartedAnimationName; //Field offset: 0x48
	public WeaponAnimEffectData[] effects; //Field offset: 0x50

	private List<GameObject> 一丘丈与丁丛丝丏丟
	{
		private get { } //Length: 436
	}

	public bool 上业丄万世丝丂丂丗
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public WeaponAnimParticleEffects() { }

	public void ActivateDefaultEffect() { }

	public void DisableEffectForAnimation(string 业丆丂丐丐丁丂丙专) { }

	[CompilerGenerated]
	public bool get_DisableAllEffects() { }

	public List<GameObject> GetListAnimEffects() { }

	private void OnAnimationFinished(string animationName) { }

	private void OnEnable() { }

	private void OnStartAnimEffects(string animationName) { }

	[CompilerGenerated]
	public void set_DisableAllEffects(bool 丒丂丐丘丂三丅丐丕) { }

	private void Start() { }

	private string 一专丂丁业丄丗丗丈() { }

	private List<GameObject> 万丗丛万不丒丁丌业() { }

	private void 丑丕与与丆丛丐丝与(WeaponAnimEffectData 丅丁丛丌丗不丒且万) { }

	private bool 专专丝东丘业丛世丁(string 一丈丈丘三三丅丁丑) { }

	private void 丕三丐丞一世下不不() { }

	internal void 丘世丌丈三丁业丟上(string 业丆丂丐丐丁丂丙专, bool 丙丆万一丁且丕丆丌) { }

	private void 丝丘丘一丑业丕万丕(WeaponAnimEffectData 丅丁丛丌丗不丒且万, bool 丟丁丈世丒丌上世丄) { }

	private WeaponAnimEffectData 丝丛一丕下丙丕与丌(string 一丈丈丘三三丅丁丑) { }

}
