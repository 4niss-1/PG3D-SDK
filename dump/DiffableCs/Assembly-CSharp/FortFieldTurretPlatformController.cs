//Type is in global namespace

internal sealed class FortFieldTurretPlatformController : PGBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<GameObject, Boolean> <>9__12_0; //Field offset: 0x8
		public static Func<GameObject, Transform> <>9__12_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool 三丞丒丗丄世三万丁(GameObject x) { }

		internal Transform 且一丞世业世与丞业(GameObject x) { }

	}

	public class BlinkData
	{
		[SerializeField]
		internal List<String> categoryName; //Field offset: 0x10
		[SerializeField]
		internal List<FortFieldTurretPlatform> blinkObjects; //Field offset: 0x18
		internal bool nowBlink; //Field offset: 0x20

		public BlinkData() { }

	}

	[CompilerGenerated]
	private sealed class 一丆丞丁业丗丈丆专
	{
		public string categoryName; //Field offset: 0x10
		public string subcategoryName; //Field offset: 0x18

		public 一丆丞丁业丗丈丆专() { }

		internal bool 丛丕丐丏世丕丐不不(BlinkData x) { }

	}

	[CompilerGenerated]
	private sealed class 丝丗丒丏丛三业丛丒
	{
		public List<Transform> itemsTransform; //Field offset: 0x10

		public 丝丗丒丏丛三业丛丒() { }

		internal bool 丈丈丒与专下丂丒丈(Transform x) { }

	}

	[CompilerGenerated]
	private sealed class 丟丕七丁丝丆丗丅丄 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public FortFieldTurretPlatformController <>4__this; //Field offset: 0x20
		public Vector3 position; //Field offset: 0x28
		public ItemRarity rarity; //Field offset: 0x34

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
		public 丟丕七丁丝丆丗丅丄(int <>1__state) { }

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

	public static FortFieldTurretPlatformController instance; //Field offset: 0x0
	private string 不丕丘三丌丕世丐三; //Field offset: 0x50
	private string 丞万三丑丌丑专业丘; //Field offset: 0x58
	[SerializeField]
	internal List<Transform> turretPlatforms; //Field offset: 0x60
	[SerializeField]
	private float blinkSpeed; //Field offset: 0x68
	[SerializeField]
	private float colorAlpha; //Field offset: 0x6C
	[SerializeField]
	internal List<BlinkData> blinkData; //Field offset: 0x70

	public FortFieldTurretPlatformController() { }

	private void Awake() { }

	public Vector3 GetNearestPlatfrom(Vector3 七万丁丞丒丒丘丛万) { }

	private void Start() { }

	[IteratorStateMachine(typeof(丟丕七丁丝丆丗丅丄))]
	private IEnumerator 丂丞丑丗丘丆丂丆丁(Vector3 七万丁丞丒丒丘丛万, ItemRarity 丕丆丐专丅一专上专) { }

	internal void 丄丟且丒七丘丁下丐(Vector3 七万丁丞丒丒丘丛万) { }

	internal void 三丌丟丞丆上丆下东(Vector3 七万丁丞丒丒丘丛万, ItemRarity 丕丆丐专丅一专上专) { }

	internal void 且丟一专丂三丌丛一(string 丁且与一丄业丟万丞, string 三丁丙丛丝丐不下丂) { }

	internal void 丕丏丟世丑丈万丛丂() { }

	internal void 丘业丛且上不丝且业(Vector3 七万丁丞丒丒丘丛万, ItemRarity 丕丆丐专丅一专上专) { }

}
