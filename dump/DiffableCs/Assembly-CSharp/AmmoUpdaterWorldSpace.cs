//Type is in global namespace

internal sealed class AmmoUpdaterWorldSpace : PGBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<GameObject, bool> <>9__31_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void 丈丞世专丞丐丛万丄(GameObject obj, bool active) { }

	}

	[CompilerGenerated]
	private sealed class 丑与丁丝丄东且不丏 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public float delay; //Field offset: 0x20
		public AmmoUpdaterWorldSpace <>4__this; //Field offset: 0x28
		public int ammoInClip; //Field offset: 0x30
		public int curAmmoInBack; //Field offset: 0x34
		public int maxAmmoInClip; //Field offset: 0x38

		private object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 5
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 5
		}

		[DebuggerHidden]
		public 丑与丁丝丄东且不丏(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	private enum 丛丈丆下七丒东下丝
	{
		N_LAST_BULLETS = 0,
		PERCENTAGE = 1,
	}

	private static readonly int 丆且万且业下丒丒丒; //Field offset: 0x0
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
	private 丛丈丆下七丒东下丝 bulletCalculationMethod; //Field offset: 0xA0
	[SerializeField]
	private bool isActivateOnlyCurrentObjects; //Field offset: 0xA4
	private bool 丐万丟丘丑丒丐丞世; //Field offset: 0xA5
	private WeaponSounds 丂丏丛丝且丞不业三; //Field offset: 0xA8
	private readonly Dictionary<Renderer, KeyValuePair<Renderer, bool>[]> 丟丈下丙七丆丌丝丝; //Field offset: 0xB0
	private bool 且一丞丆一丂上业丁; //Field offset: 0xB8
	private bool 丏丂丕丒丘专专丈与; //Field offset: 0xB9

	private bool 丂丒丟丝三且丆七丕
	{
		 get { } //Length: 223
	}

	private static AmmoUpdaterWorldSpace() { }

	public AmmoUpdaterWorldSpace() { }

	private void Awake() { }

	private void Update() { }

	[IteratorStateMachine(typeof(丑与丁丝丄东且不丏))]
	private IEnumerator 丁丄丐东丙丈丐丑专(float 东丄三丑丁丁丌丏丙, int 丗丛下且丆丘丟丄东, int 与丒七丞丗丄丕东丒, int 丞丙下丌与与七丛丘) { }

	private void 丄丅丑丒丝世下丏丌(T[] 丗丄与丛丙丏丂不丆, int 丗丛下且丆丘丟丄东, int 丞丙下丌与与七丛丘, Action<T, bool> 丅专丌东丑丕丐丒丑) { }

	private void 丄世丛下丂丏丑专与(int 下丁丗丗丆丘上丟丏, int 与丒七丞丗丄丕东丒, int 丞丙下丌与与七丛丘) { }

	private void 丈世丛丛丘丆世丐丟(int 丗丛下且丆丘丟丄东, int 丞丙下丌与与七丛丘) { }

	private string 丑丁专丗三专丆万丁(int 丁丂丝业丑且丄且丘, int 丒丆丘丝丂丌一一七) { }

	private void 丒丈丏业丝丈东丗东(Renderer 丅丑不丛业七一丄丘, bool 丕丏东丈丘丏东丏一) { }

	private bool 且丑丂丐丒丅东丄丟() { }

	private void 丝丅万七丞下丌丗下(int 丗丛下且丆丘丟丄东, int 丞丙下丌与与七丛丘) { }

	private string 丞一万业丄丒丕与与(int 丁丂丝业丑且丄且丘, int 丒丆丘丝丂丌一一七) { }

	private string 丞一万业丄丒丕与与(int 丁丂丝业丑且丄且丘) { }

}
