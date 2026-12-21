//Type is in global namespace

[DisallowMultipleComponent]
internal sealed class FreeAwardShowHandler : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Transform, Boolean> <>9__0_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool 一丞丌丐丙下丟丈丝(Transform r) { }

	}

	[CompilerGenerated]
	private sealed class 下一丒丗丌三丛东丞 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public FreeAwardShowHandler <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		private WaitForSecondsRealtime <waitForSecondsRealtime>5__2; //Field offset: 0x30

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
		public 下一丒丗丌三丛东丞(int <>1__state) { }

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

	private enum 丑一不丂东万万一丄 : int
	{
		None = 0,
		Gems = 1,
		Trygun = 2,
	}

	[CompilerGenerated]
	private sealed class 且丙丐丑丄丏丌丒七 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public FreeAwardShowHandler <>4__this; //Field offset: 0x20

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
		public 且丙丐丑丄丏丌丒七(int <>1__state) { }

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

	[CompilerGenerated]
	private sealed class 东丟丛丙丆丝丗丘丆 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public FreeAwardShowHandler <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		private DateTime <nextTimeEnabledEffective>5__2; //Field offset: 0x30
		private WaitForSecondsRealtime <waitForSecondsRealtime>5__3; //Field offset: 0x38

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
		public 东丟丛丙丆丝丗丘丆(int <>1__state) { }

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

	[CompilerGenerated]
	private static FreeAwardShowHandler <不丘世丆丞与世上七>k__BackingField; //Field offset: 0x0
	private static Color 丁丒下丕丘东业世丗; //Field offset: 0x8
	private static Color 专世丄与世丁丒丂与; //Field offset: 0x18
	private bool 丅一与上万万三且丞; //Field offset: 0x20
	private 丑一不丂东万万一丄 丄不七丅丛上丘丆不; //Field offset: 0x24
	private Collider 一下不丛一东丁丆业; //Field offset: 0x28
	[SerializeField]
	private TextMeshBounds _headerTextTimer; //Field offset: 0x30
	private 丑一不丂东万万一丄 丛丞丞专丐东丂丈七; //Field offset: 0x38
	private CancellationTokenSource 丆丈下丌丏三专不七; //Field offset: 0x40
	public GameObject chestModelGems; //Field offset: 0x48
	public GameObject freeAwardGuiPrefab; //Field offset: 0x50
	public TextMeshBounds HeaderTextGems; //Field offset: 0x58
	[SerializeField]
	private GameObject _chestModelTrygun; //Field offset: 0x60
	[SerializeField]
	private TextMeshBounds _headerTextTrygun; //Field offset: 0x68
	private BoxCollider 万丑与丗万不不丐丕; //Field offset: 0x70
	private readonly ValueTuple<Vector3, Vector3> 丞丈东丕丝丘丕下丐; //Field offset: 0x78
	private readonly ValueTuple<Vector3, Vector3> 不丒丟丛丒丁丙丞东; //Field offset: 0x90

	public bool 七丌与东上丂丗丑丌
	{
		 get { } //Length: 127
		 set { } //Length: 133
	}

	private static bool 七丘丒丙丄东与丞丛
	{
		private get { } //Length: 64
	}

	internal static FreeAwardShowHandler 下专专丆丞下东丂万
	{
		[CompilerGenerated]
		internal get { } //Length: 78
		[CompilerGenerated]
		private set { } //Length: 105
	}

	private Collider 不下东丆丏丐与丟丘
	{
		private get { } //Length: 5
	}

	private TextMeshBounds 丒业万丏丆不且丒丙
	{
		private get { } //Length: 5
	}

	private static FreeAwardShowHandler() { }

	private FreeAwardShowHandler() { }

	private void Awake() { }

	public bool get_IsInteractable() { }

	public void OnClick() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void set_IsInteractable(bool 丒丂丐丘丂三丅丐丕) { }

	private void Start() { }

	private void Update() { }

	private void 丂丂七世丑三丄专丂(bool 丑丂丟丏世丏丌丑丄) { }

	internal static void 丂丌丝丝丈丟丕丂万(bool 丁丌丕丈丐下七三丕) { }

	[IteratorStateMachine(typeof(东丟丛丙丆丝丗丘丆))]
	private IEnumerator 丄丌丄与世丗丗一与(DateTime 且三丙丏丑丈丂丙且, float 丟丐万丟丝丂下与下, CancellationToken 与七业丆丈三专业一) { }

	private void 丅丒七丁丒丟丁丏专(bool 丘七世一丏丗丌丅不, GameObject 丌七东三丘丘三丕万) { }

	private void 丆丐三丅上丂丕业东(GameObject 丆丅丐丌丄世丁丟且) { }

	private static void 万丘不上世三丞丙万(string 丘丝丛丌丌七丏东丗) { }

	private void 丈丑业丞丁丙且专丕(丑一不丂东万万一丄 丈不不丕丂丝丄丄下, DateTime 且三丙丏丑丈丂丙且, float 与一丆丘世丑丄丈一) { }

	private void 三丄丌丅三丑三下与(丑一不丂东万万一丄 丈不不丕丂丝丄丄下, Nullable<DateTime> 且三丙丏丑丈丂丙且) { }

	internal static bool 上一万丙七万丆且丐(out string 丅丞下下下专下丏丕) { }

	private void 上三丐丄丟丐丄与丁(object 丈丌与东不丁丌丏东, EventArgs 世与丄不丕上世丄丆) { }

	private void 上丌丑世丏万丝世上(bool 丑丂丟丏世丏丌丑丄) { }

	private static bool 上不世且丆世丟丌丘() { }

	private void 上丞丈丛丈丙与丈丛() { }

	[IteratorStateMachine(typeof(下一丒丗丌三丛东丞))]
	private IEnumerator 丌丛丛丞三丛丂上与(DateTime 且三丙丏丑丈丂丙且, float 丟丐万丟丝丂下与下, CancellationToken 与七业丆丈三专业一) { }

	private Collider 不丌不丞丗丛专三丙() { }

	[CompilerGenerated]
	private static void 丏丂丟丑丈专七丟下(FreeAwardShowHandler 丒丂丐丘丂三丅丐丕) { }

	private void 丏丕丒丞丅三丕丑专(bool 丟丁丈世丒丌上世丄, string 丁业丞万丌丄丘丕上) { }

	private void 丐丈与东东丙万上下(丑一不丂东万万一丄 丈不不丕丂丝丄丄下) { }

	private void 丑上且与丛与丐业三(object 丈丌与东不丁丌丏东, 不丄丟丐丙丘丈丕丟 世与丄不丕上世丄丆) { }

	[CompilerGenerated]
	internal static bool 丑丗丏丐世丅三丙不(string 丙丟丕东丒业丕且三, out string 与丏丂万一丌不万丂) { }

	private void 丒一丆丆丘丆丁丙丆() { }

	[CompilerGenerated]
	internal static FreeAwardShowHandler 专丅丈丅丗七一丕丛() { }

	private void 且且丘东上专万丏丛(bool 且专丆丑与丂丟不与 = false) { }

	private void 世一丕不丆世丁丗东(bool 丑丅丒专丝万丁丏业) { }

	private TextMeshBounds 丘丕业丅丟丅丁丐丈() { }

	private void 丙丆丞丂丛丄丄丒丐() { }

	private bool 业丘丈丒丒丟丁丂丘() { }

	[CompilerGenerated]
	[IteratorStateMachine(typeof(且丙丐丑丄丏丌丒七))]
	private IEnumerator 丝一丗与丙丕丘丘丏() { }

}
