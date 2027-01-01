//Type is in global namespace

internal sealed class FreeAwardChestWeaponController : PGBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal void 丂且丒专一丂三上丗(bool <p0>) { }

	}

	[CompilerGenerated]
	private sealed class 丁丟丆丅专七万万三
	{
		public GameObject weapon; //Field offset: 0x10
		public Transform parent; //Field offset: 0x18
		public int layer; //Field offset: 0x20

		public 丁丟丆丅专七万万三() { }

		internal void 三丑丏专上丗丈丝万(GameObject manipulateObject, Vector3 positionShop, Vector3 rotationShop, string readableName, float scaleCoefShop, int tier, int league) { }

		internal void 丘世丝丗丝丈丄丞丙(GameObject loaded) { }

	}

	[CompilerGenerated]
	private sealed class 东丄专丐丑与丏丟与
	{
		private sealed class <<ShowWeapon>g__ShowWeaponCoroutine|0>d : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int <>1__state; //Field offset: 0x10
			private object <>2__current; //Field offset: 0x18
			private 丁丟丆丅专七万万三 <>8__1; //Field offset: 0x20
			public 东丄专丐丑与丏丟与 <>4__this; //Field offset: 0x28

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
			public <<ShowWeapon>g__ShowWeaponCoroutine|0>d(int <>1__state) { }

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

		public FreeAwardChestWeaponController <>4__this; //Field offset: 0x10
		public ItemRecord rec; //Field offset: 0x18

		public 东丄专丐丑与丏丟与() { }

		[IteratorStateMachine(typeof(<<ShowWeapon>g__ShowWeaponCoroutine|0>d))]
		internal IEnumerator 丂三世丅丄上世业丂() { }

	}

	[CompilerGenerated]
	private static Action<bool> 业丝丆世且丝下七丄; //Field offset: 0x0
	private const float 丟丑且丞丘七丘丅且; //Field offset: 0x0
	[SerializeField]
	private GameObject _chest; //Field offset: 0x50
	[SerializeField]
	private Animation _weaponAnimation; //Field offset: 0x58
	[SerializeField]
	private Transform _weaponParent; //Field offset: 0x60
	private int 丐丞丅丈不且业且丛; //Field offset: 0x68
	private float 上丈世丘丛丅丙专丙; //Field offset: 0x6C
	private Coroutine 下丗丈丈下下万且丘; //Field offset: 0x70

	internal static event Action<bool> 业丝丆世且丝下七丄
	{
		[CompilerGenerated]
		 add { } //Length: 257
		[CompilerGenerated]
		 remove { } //Length: 257
	}

	private static bool 万丆丅与业丌丁丘丛
	{
		 get { } //Length: 64
	}

	internal static bool 丞专丅业万业丞且丛
	{
		 get { } //Length: 295
	}

	private static FreeAwardChestWeaponController() { }

	public FreeAwardChestWeaponController() { }

	private void OnDestroy() { }

	private void Update() { }

	[CompilerGenerated]
	internal static void 一业万丝丌业丘业丅(Action<bool> 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	internal static void 丄世专丏丝丆业且丝(Action<bool> 丁丗世下七丒丑丏丒) { }

	private void 丏丐万万丐东丙东一() { }

	internal static bool 丑丟丗丝七丙丞三下() { }

	private void 丒业丞丗七丈与不丕() { }

	private static bool 丙万东丝丕丅丏下丒() { }

	private void 丟业丌丒专丄丄丁与() { }

}
