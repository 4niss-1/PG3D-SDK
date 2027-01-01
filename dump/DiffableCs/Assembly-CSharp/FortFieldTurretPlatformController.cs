//Type is in global namespace

internal sealed class FortFieldTurretPlatformController : PGBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<GameObject, bool> <>9__12_0; //Field offset: 0x8
		public static Func<GameObject, Transform> <>9__12_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool 丕丘丙且专且且七丗(GameObject x) { }

		internal Transform 丟丁丗丄与丆丞丞丗(GameObject x) { }

	}

	internal class BlinkData
	{
		[SerializeField]
		internal List<string> categoryName; //Field offset: 0x10
		[SerializeField]
		internal List<FortFieldTurretPlatform> blinkObjects; //Field offset: 0x18
		internal bool nowBlink; //Field offset: 0x20

		public BlinkData() { }

	}

	[CompilerGenerated]
	private sealed class 三丝丑上下一丘丒丈
	{
		public string categoryName; //Field offset: 0x10
		public string subcategoryName; //Field offset: 0x18

		public 三丝丑上下一丘丒丈() { }

		internal bool 丄丑与丑丑丕与丘丁(BlinkData x) { }

	}

	[CompilerGenerated]
	private sealed class 与丈不丗东丘丕丂丐 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public FortFieldTurretPlatformController <>4__this; //Field offset: 0x20
		public Vector3 position; //Field offset: 0x28
		public ItemRarity rarity; //Field offset: 0x34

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
		public 与丈不丗东丘丕丂丐(int <>1__state) { }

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

	[CompilerGenerated]
	private sealed class 东丄专丐丑与丏丟与
	{
		public List<Transform> itemsTransform; //Field offset: 0x10

		public 东丄专丐丑与丏丟与() { }

		internal bool 世一丐世业丄且丙万(Transform x) { }

	}

	public static FortFieldTurretPlatformController instance; //Field offset: 0x0
	private string 丒丌丐万丑丞丆丕一; //Field offset: 0x50
	private string 丑丆业丒丂丌世丙丂; //Field offset: 0x58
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

	public Vector3 GetNearestPlatfrom(Vector3 丘丘丒下且七下丄丁) { }

	private void Start() { }

	[IteratorStateMachine(typeof(与丈不丗东丘丕丂丐))]
	private IEnumerator 丄丁丅世上丝丑丙且(Vector3 丘丘丒下且七下丄丁, ItemRarity 专丆万丘业世丌专与) { }

	internal void 丄业且万业与丄丝丟(Vector3 丘丘丒下且七下丄丁, ItemRarity 专丆万丘业世丌专与) { }

	internal void 丆丐上丌业丐七丘丈(Vector3 丘丘丒下且七下丄丁) { }

	internal void 丐一丐丅丙丏丅丈丑() { }

	internal void 世三丞丟丂世丂一丐(string 业万丙与三丆丑上与, string 丕丒丄与万丒东三丗) { }

	internal void 丝丆一丟丈一丙丌丏(Vector3 丘丘丒下且七下丄丁, ItemRarity 专丆万丘业世丌专与) { }

}
