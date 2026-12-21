//Type is in global namespace

internal sealed class OpenCloseDoorTriggerByPlayers : PGBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Player_move_c, Boolean> <>9__33_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool 七丛万丆世丗与业丌(Player_move_c x) { }

	}

	[CompilerGenerated]
	private sealed class 专东东丕七丌丗且丑 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public OpenCloseDoorTriggerByPlayers <>4__this; //Field offset: 0x20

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
		public 专东东丕七丌丗且丑(int <>1__state) { }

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

	private List<Player_move_c> 丘丄丐万七丏专业七; //Field offset: 0x50
	[SerializeField]
	private List<OpenCloseDoor> doors; //Field offset: 0x58
	[SerializeField]
	private List<AudioSource> doorsAudioSource; //Field offset: 0x60
	[SerializeField]
	private AudioClip openDoorAudioClip; //Field offset: 0x68
	[SerializeField]
	private AudioClip closeDoorAudioClip; //Field offset: 0x70
	[SerializeField]
	private AudioClip forceCloseDoorAudioClip; //Field offset: 0x78
	[SerializeField]
	private AudioClip forceOpenDoorAudioClip; //Field offset: 0x80
	private bool 丝丛丌丕东东下丏丝; //Field offset: 0x88
	[SerializeField]
	private List<GameObject> enableWhenForceClose; //Field offset: 0x90
	[SerializeField]
	private List<Collider> allDoorsColliders; //Field offset: 0x98
	private bool 与一丏上下丕专世丁; //Field offset: 0xA0
	private bool 丅三三丒丄丑万上丆; //Field offset: 0xA1
	private bool 丅三一且上丙丆不丆; //Field offset: 0xA2
	private bool 丁丁丝丅世丙丒丒丘; //Field offset: 0xA3
	private bool 丆七丄不丕专丝与一; //Field offset: 0xA4

	private int 丝万丟下下一丏丝丗
	{
		private get { } //Length: 60
	}

	public OpenCloseDoorTriggerByPlayers() { }

	private void OnTriggerEnter(Collider 丑丙与与万不世丈三) { }

	private void OnTriggerExit(Collider 丑丙与与万不世丈三) { }

	private void Start() { }

	private void Update() { }

	private void 一七且丆丈与下丟丌() { }

	private void 丄丁一丒一丅业丝丒() { }

	private void 丄丒下一世丂不丆丆() { }

	private void 万丆丕丄丘丟丑丘与() { }

	internal void 丈丂上丟丅世丒丝与() { }

	private void 上丕丒不不东与丂世() { }

	private void 专丂丙专上丈丐丟丄(bool 丐丞丕丂业不丄丆丙 = false) { }

	private void 丗丄不丌不丈丒不丈(bool 东丂丘丅丄下丐三业) { }

	private int 且三三丆丏业丕丐丌() { }

	private void 且东且专丘丌丅专世() { }

	private void 丘丈丏不专丟丂且丙() { }

	private void 东与业丑丌世丙不万(AudioClip 与下丂丅丛世丒丝丆) { }

	internal void 丝丐丒一不丙一丘丙() { }

	[IteratorStateMachine(typeof(专东东丕七丌丗且丑))]
	private IEnumerator 丟丕丈丗丕丘且丝丅() { }

}
