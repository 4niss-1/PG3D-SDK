//Type is in global namespace

public class RespawnWindowController : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Player_move_c, int> <>9__14_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal int 不一丝丏丐丁丞丞丌(Player_move_c x) { }

	}

	[CompilerGenerated]
	private sealed class 上不丏丈东丟世上丒 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public 东丟一丝丝三丛万丈 killerInfo; //Field offset: 0x20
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
		public 上不丏丈东丟世上丒(int <>1__state) { }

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
	private sealed class 且东丂丒丑上丛三且
	{
		public int maxScore; //Field offset: 0x10

		public 且东丂丒丑上丛三且() { }

		internal bool 丘七丐世一丕丏丌丒(Player_move_c x) { }

	}

	[SerializeField]
	private PrefabHandler _respawnWindowPrefab; //Field offset: 0x20
	[SerializeField]
	private PrefabHandler _respawnWindowWinterPrefab; //Field offset: 0x28
	[SerializeField]
	private PrefabHandler _respawnWindowFDPrefab; //Field offset: 0x30
	[SerializeField]
	private PrefabHandler _respawnWindowEPrefab; //Field offset: 0x38
	private 丝丌万丕专专且万丅<RespawnWindow> 丈丈丙丐下丄丛业丄; //Field offset: 0x40

	public RespawnWindow 丂丈七丛万与丙丒与
	{
		 get { } //Length: 388
	}

	public bool 东不丐丌丛下东一丆
	{
		 get { } //Length: 145
	}

	public RespawnWindowController() { }

	public void Close() { }

	public bool get_isShown() { }

	public RespawnWindow get_window() { }

	public void HandleBackClick() { }

	private void 上丘专一丁丕丈丞丂(ref bool 丘世丕丛丞与丒七丄) { }

	private void 下专丂丈世且丁东万(东丟一丝丝三丛万丈 七业东专丑丆不上丗) { }

	[IteratorStateMachine(typeof(上不丏丈东丟世上丒))]
	internal IEnumerator 丛丅丅下丆丐丆业丆(东丟一丝丝三丛万丈 七业东专丑丆不上丗, float 上业与丏业下七丅万, CancellationToken 专丒丕三丛丆丛丑丌, Vector3 丙一丗上丝丁丁与世, Quaternion 丘丏不丕丟世丁丁丁) { }

	internal void 丛丒丅丘丏东下万丙(bool 丈丆丁且丗一不丑丞 = false) { }

}
