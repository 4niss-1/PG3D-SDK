namespace PGCompany.Campaign._5Chapter;

public sealed class BackgroundAudioSwitcher : PGBehaviour
{
	[CompilerGenerated]
	private sealed class 下不丐丈丕专丆专东 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public float fadeDuration; //Field offset: 0x20
		public BackgroundAudioSwitcher <>4__this; //Field offset: 0x28
		public AudioClip newClip; //Field offset: 0x30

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
		public 下不丐丈丕专丆专东(int <>1__state) { }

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
	private sealed class 丗且专七丏上丕丘且 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public float duration; //Field offset: 0x20
		public BackgroundAudioSwitcher <>4__this; //Field offset: 0x28
		public float to; //Field offset: 0x30
		public float from; //Field offset: 0x34
		private float <time>5__2; //Field offset: 0x38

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
		public 丗且专七丏上丕丘且(int <>1__state) { }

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
	private sealed class 业丟万万七且万丞丄 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public BackgroundAudioSwitcher <>4__this; //Field offset: 0x20
		public float fadeDuration; //Field offset: 0x28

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
		public 业丟万万七且万丞丄(int <>1__state) { }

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

	public static AudioSource AudioSource; //Field offset: 0x0
	private static float 丁丑世丅七丅三丂丂; //Field offset: 0x8
	[SerializeField]
	private AudioSource audioSource; //Field offset: 0x50
	[Min(0)]
	[SerializeField]
	private float defaultFadeDuration; //Field offset: 0x58
	[SerializeField]
	private bool playBackgroundMusicOnStart; //Field offset: 0x5C
	[SerializeField]
	private AudioClip battleClip; //Field offset: 0x60
	[SerializeField]
	private AudioClip bossClip; //Field offset: 0x68
	private Coroutine 丐丑丅丂业不业丏业; //Field offset: 0x70

	private static BackgroundAudioSwitcher() { }

	public BackgroundAudioSwitcher() { }

	private void Awake() { }

	public void EnterBattle() { }

	public void EnterBoss() { }

	public void PlayTrack(AudioClip 丆世丑丛丄丂丐上七, Nullable<Single> 丘一丌丆专与丛与丄 = null, bool 丑丟丘丂丘上三三与 = false) { }

	public static void SetBackgroundMusicEnabled(bool 三且丘丆七东一丞一) { }

	public static void SetBackgroundMusicVolume(float 丁丄下专一且下丕上) { }

	private void Start() { }

	public void StopTrack(Nullable<Single> 丘一丌丆专与丛与丄 = null) { }

	[IteratorStateMachine(typeof(下不丐丈丕专丆专东))]
	private IEnumerator 丁丂丄丁丌丒丘丏与(AudioClip 下丘丑丁上丒丝与丈, float 丘一丌丆专与丛与丄) { }

	[IteratorStateMachine(typeof(业丟万万七且万丞丄))]
	private IEnumerator 丈与与丛专丐三下丝(float 丘一丌丆专与丛与丄) { }

	private void 上丛丆东一东丐三上() { }

	private void 不与丌丏丗世丙丁丁() { }

	[IteratorStateMachine(typeof(丗且专七丏上丕丘且))]
	private IEnumerator 丒丁丈丁丄上丗丂丟(float 丘丞丏下且丛丒上丈, float 丟丛上丗三丒丗丘丁, float 上丆丈丗且丝丙丞七) { }

}
