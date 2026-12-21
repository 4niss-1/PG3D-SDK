//Type is in global namespace

internal sealed class AmmoUpdaterWorldSpace : PGBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<GameObject, Boolean> <>9__31_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void 丌丟世七三丛下丝丈(GameObject obj, bool active) { }

	}

	private enum 世与丞上专丝东丁万 : int
	{
		N_LAST_BULLETS = 0,
		PERCENTAGE = 1,
	}

	[CompilerGenerated]
	private sealed class 业三丌丙三丛上丑丞 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public float delay; //Field offset: 0x20
		public AmmoUpdaterWorldSpace <>4__this; //Field offset: 0x28
		public int ammoInClip; //Field offset: 0x30
		public int curAmmoInBack; //Field offset: 0x34
		public int maxAmmoInClip; //Field offset: 0x38

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public 业三丌丙三丛上丑丞(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	private static readonly int 一丑丗东丕与丐丗丘; //Field offset: 0x0
	[SerializeField]
	[Tooltip("используется ли текст")]
	private bool isUseText; //Field offset: 0x50
	[SerializeField]
	[Tooltip("компонент текста для отображения пуль")]
	private TextMesh textMesh; //Field offset: 0x58
	[SerializeField]
	[Tooltip("показывать ли общее оставшееся количество патронов, например при выключенном будет показывать 5, при включенном 5/30 ")]
	private bool textMeshShowBackpack; //Field offset: 0x60
	[SerializeField]
	[Tooltip("используется ли слайдер")]
	private bool isUseSlider; //Field offset: 0x61
	[SerializeField]
	[Tooltip("MeshRenderer слайдера. Сам слайдер должен быть квадом, на котором висит материал с текстурой градиента и шейдером Cubic/Universal, в шейдере должен быть активен alpha clip. При настройке в префабе следует покрутить alpha threshold, чтобы убедиться что слайдер двигается в нужную сторону")]
	private MeshRenderer sliderMesh; //Field offset: 0x68
	[SerializeField]
	[Tooltip("использовать ли выключаемые пули")]
	private bool isUseBullets; //Field offset: 0x70
	[SerializeField]
	[Tooltip("пытаться ли показывать честные пули")]
	private bool isFairBullets; //Field offset: 0x71
	[SerializeField]
	[Tooltip("список Renderer’ов пуль, порядок важен, чем выше объект в списке тем позже выключается")]
	private Renderer[] bulletRenderers; //Field offset: 0x78
	[SerializeField]
	[Tooltip("выключать вместе с Renderer’ами из Bullet Renderers все их дочерние Renderer’ы (например, эффекты). При включении обратно дочерние Renderer’ы возвращаются в исходное состояние из префаба")]
	private bool isDisableChildRenderers; //Field offset: 0x80
	[SerializeField]
	[Tooltip("список GameObject’ов пуль, порядок важен, чем выше объект в списке тем позже выключается")]
	private bool isUseBulletObjects; //Field offset: 0x81
	[SerializeField]
	private GameObject[] bulletObjects; //Field offset: 0x88
	[SerializeField]
	[Tooltip("компонент animation который хранит все анимации пушек, должен быть заполнен если используются пули")]
	private Animation animation; //Field offset: 0x90
	[SerializeField]
	[Tooltip("во время перезарядки лента должна полностью уходить за пределы экрана, а возвращаться уже полная. Это значение в секундах определяет, через какое время после начала анимации перезарядки включатся пули. Выставить так чтобы это не было заметно.")]
	private float ClipUpdateDelay; //Field offset: 0x98
	[SerializeField]
	[Tooltip("то же самое, что предыдущее, но работает если есть отдельная анимация для пустой ленты")]
	private float EmptyClipUpdateDelay; //Field offset: 0x9C
	[SerializeField]
	private 世与丞上专丝东丁万 bulletCalculationMethod; //Field offset: 0xA0
	[SerializeField]
	private bool isActivateOnlyCurrentObjects; //Field offset: 0xA4
	private bool 丝丌丁丗东丄丞丙与; //Field offset: 0xA5
	private WeaponSounds 东丗东丘丝丙丟丆丆; //Field offset: 0xA8
	private readonly Dictionary<Renderer, KeyValuePair`2<Renderer, Boolean>[]> 丆丛丂丅一下丐丗上; //Field offset: 0xB0
	private bool 业东业丄与丑一丒丂; //Field offset: 0xB8
	private bool 丑丆丝丕三丘丒丒丈; //Field offset: 0xB9

	private bool 丈七万丛丐丝丏丗不
	{
		private get { } //Length: 223
	}

	private static AmmoUpdaterWorldSpace() { }

	public AmmoUpdaterWorldSpace() { }

	private void Awake() { }

	private void Update() { }

	private string 一丂丟丌万丛不三丞(int 丝七三丐不丁丗七世, int 世丗丅下不丈一且丄) { }

	private string 一丂丟丌万丛不三丞(int 丝七三丐不丁丗七世) { }

	private string 丄丄丘丒丝三七丁丝(int 丝七三丐不丁丗七世, int 世丗丅下不丈一且丄) { }

	private void 万丈丘丛丕丞与专丘(T[] 世丟丞丝三丝丗丁丆, int 丙丒丈丂三丗丙丄丑, int 专丕丗丛丏丅丛上且, Action<T, Boolean> 不丝丐丄与三丈丆丏) { }

	private void 丌丆丏且下丅丙丒一(int 丙丒丈丂三丗丙丄丑, int 专丕丗丛丏丅丛上且) { }

	private void 且丙丝一丂丒丌专丛(int 丙丒丈丂三丗丙丄丑, int 专丕丗丛丏丅丛上且) { }

	private void 丘丛丘丌丂下与丅丏(Renderer 不丆丘丝丞上丄上世, bool 三且丘丆七东一丞一) { }

	[IteratorStateMachine(typeof(业三丌丙三丛上丑丞))]
	private IEnumerator 业东万世丟万业世丁(float 世专丏丘丌下业与丄, int 丙丒丈丂三丗丙丄丑, int 丆万丈丆世专丞丙丑, int 专丕丗丛丏丅丛上且) { }

	private bool 丞丝万世丙下与丏七() { }

	private void 丟三丌专丗丛丛七丕(int 丈丂丙丄丘丁与丝三, int 丆万丈丆世专丞丙丑, int 专丕丗丛丏丅丛上且) { }

}
