//Type is in global namespace

public class RespawnWindowController : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Player_move_c, Int32> <>9__14_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal int 丗世丒世丗且下丅丆(Player_move_c x) { }

	}

	[CompilerGenerated]
	private sealed class 七丒丂丆丗东丏与下 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public 七三丈丅三七丂丈一 killerInfo; //Field offset: 0x20
		public RespawnWindowController <>4__this; //Field offset: 0x28
		public Vector3 cameraPosition; //Field offset: 0x30
		public Quaternion cameraRotation; //Field offset: 0x3C
		public float seconds; //Field offset: 0x4C
		public CancellationToken token; //Field offset: 0x50
		private SkinName <skinNameComponent>5__2; //Field offset: 0x58
		private float <closeTime>5__3; //Field offset: 0x60
		private bool <showCharacter>5__4; //Field offset: 0x64
		private bool <killCharacter>5__5; //Field offset: 0x65
		private float <allowCloseTime>5__6; //Field offset: 0x68
		private bool <showCursor>5__7; //Field offset: 0x6C
		private float <freeCameraTimer>5__8; //Field offset: 0x70
		private float <closeTimeDiff>5__9; //Field offset: 0x74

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
		public 七丒丂丆丗东丏与下(int <>1__state) { }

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
	private sealed class 三丑丆丂丅世丅丅丐
	{
		public int maxScore; //Field offset: 0x10

		public 三丑丆丂丅世丅丅丐() { }

		internal bool 丁与丌专不三业丟丌(Player_move_c x) { }

	}

	[SerializeField]
	private PrefabHandler _respawnWindowPrefab; //Field offset: 0x20
	[SerializeField]
	private PrefabHandler _respawnWindowWinterPrefab; //Field offset: 0x28
	[SerializeField]
	private PrefabHandler _respawnWindowFDPrefab; //Field offset: 0x30
	[SerializeField]
	private PrefabHandler _respawnWindowEPrefab; //Field offset: 0x38
	private 丆丐丛专下丂丗且丗<RespawnWindow> 丄与七丈丛丟丄丗丑; //Field offset: 0x40

	public RespawnWindow 丙丁丝丁丐丑丛不丌
	{
		 get { } //Length: 388
	}

	public bool 丝丗业丕丙丗丕业下
	{
		 get { } //Length: 145
	}

	public RespawnWindowController() { }

	public void Close() { }

	public bool get_isShown() { }

	public RespawnWindow get_window() { }

	public void HandleBackClick() { }

	private void 七一丏丕三丟丟丑丛(七三丈丅三七丂丈一 丕与丂上丑丄专丈丘) { }

	[IteratorStateMachine(typeof(七丒丂丆丗东丏与下))]
	internal IEnumerator 下丘丕万丕丒丁丏三(七三丈丅三七丂丈一 丕与丂上丑丄专丈丘, float 与业业丛丙三丏七丟, CancellationToken 丏丙七丙丘与丅丏不, Vector3 丑丝丌不且万东世丗, Quaternion 万世丗丝丝丑丂世三) { }

	internal void 世上丏丁丘丗与丘丝(bool 上一丛丂丛丌且丐丒 = false) { }

	private void 丟且七不上丏丒不世(ref bool 丏丞丕专丂上丂七上) { }

}
