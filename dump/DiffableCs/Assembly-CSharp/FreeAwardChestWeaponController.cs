//Type is in global namespace

internal sealed class FreeAwardChestWeaponController : PGBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal void 丑丌且东丒丞丘丑三(bool <p0>) { }

	}

	[CompilerGenerated]
	private sealed class 丆下丆丆丐下丗业万
	{
		public GameObject weapon; //Field offset: 0x10
		public Transform parent; //Field offset: 0x18
		public int layer; //Field offset: 0x20

		public 丆下丆丆丐下丗业万() { }

		internal void 丆东上丕东丛专丝丄(GameObject manipulateObject, Vector3 positionShop, Vector3 rotationShop, string readableName, float scaleCoefShop, int tier, int league) { }

		internal void 与丂丟丘丝丅丑丛丂(GameObject loaded) { }

	}

	[CompilerGenerated]
	private sealed class 丝丗丒丏丛三业丛丒
	{
		private sealed class <<ShowWeapon>g__ShowWeaponCoroutine|0>d : IEnumerator<Object>, IEnumerator, IDisposable
		{
			private int <>1__state; //Field offset: 0x10
			private object <>2__current; //Field offset: 0x18
			private 丆下丆丆丐下丗业万 <>8__1; //Field offset: 0x20
			public 丝丗丒丏丛三业丛丒 <>4__this; //Field offset: 0x28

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
			public <<ShowWeapon>g__ShowWeaponCoroutine|0>d(int <>1__state) { }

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

		public FreeAwardChestWeaponController <>4__this; //Field offset: 0x10
		public ItemRecord rec; //Field offset: 0x18

		public 丝丗丒丏丛三业丛丒() { }

		[IteratorStateMachine(typeof(<<ShowWeapon>g__ShowWeaponCoroutine|0>d))]
		internal IEnumerator 丐丙东丁丂世丅丄丄() { }

	}

	[CompilerGenerated]
	private static Action<Boolean> 丑丗一丆丒丂丛下丈; //Field offset: 0x0
	private const float 丄万下下丌不丛丒业; //Field offset: 0x0
	[SerializeField]
	private GameObject _chest; //Field offset: 0x50
	[SerializeField]
	private Animation _weaponAnimation; //Field offset: 0x58
	[SerializeField]
	private Transform _weaponParent; //Field offset: 0x60
	private int 丁万丁丂丞三三丏丗; //Field offset: 0x68
	private float 不七上丘上丄丝下一; //Field offset: 0x6C
	private Coroutine 丞世且业世丅丙且丑; //Field offset: 0x70

	internal static event Action<Boolean> 丑丗一丆丒丂丛下丈
	{
		[CompilerGenerated]
		internal add { } //Length: 257
		[CompilerGenerated]
		internal remove { } //Length: 257
	}

	internal static bool 七专业丒一丛下丛下
	{
		internal get { } //Length: 295
	}

	private static bool 七丘丒丙丄东与丞丛
	{
		private get { } //Length: 64
	}

	private static FreeAwardChestWeaponController() { }

	public FreeAwardChestWeaponController() { }

	private void OnDestroy() { }

	private void Update() { }

	private void 丂丗丌万一丘上丅上() { }

	private void 丆上丆丅东丄丟上丙() { }

	private static bool 上不世且丆世丟丌丘() { }

	private void 下丘丑丐丞丗七三丝() { }

	[CompilerGenerated]
	internal static void 丘万下丅丒世东上一(Action<Boolean> 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	internal static void 丘丒专丁丗东上丏丞(Action<Boolean> 丒丂丐丘丂三丅丐丕) { }

	internal static bool 丟不万丁丕丑东与业() { }

}
