namespace PGCompany.Campaign._5Chapter;

public sealed class BackgroundAudioSwitcher : PGBehaviour
{
	[CompilerGenerated]
	private sealed class 丛与丕丅丅丕一与丝 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public BackgroundAudioSwitcher <>4__this; //Field offset: 0x20
		public float fadeDuration; //Field offset: 0x28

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
		public 丛与丕丅丅丕一与丝(int <>1__state) { }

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
	private sealed class 东上三丕业丅丗丒丞 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public float duration; //Field offset: 0x20
		public BackgroundAudioSwitcher <>4__this; //Field offset: 0x28
		public float to; //Field offset: 0x30
		public float from; //Field offset: 0x34
		private float <time>5__2; //Field offset: 0x38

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
		public 东上三丕业丅丗丒丞(int <>1__state) { }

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
	private sealed class 丟丆丅丗三三丗丗丆 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public float fadeDuration; //Field offset: 0x20
		public BackgroundAudioSwitcher <>4__this; //Field offset: 0x28
		public AudioClip newClip; //Field offset: 0x30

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
		public 丟丆丅丗三三丗丗丆(int <>1__state) { }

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

	public static AudioSource AudioSource; //Field offset: 0x0
	private static float 七丏丝七丈丙丒万与; //Field offset: 0x8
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
	private Coroutine 一七万丅世丙上丌东; //Field offset: 0x70

	private static BackgroundAudioSwitcher() { }

	public BackgroundAudioSwitcher() { }

	private void Awake() { }

	public void EnterBattle() { }

	public void EnterBoss() { }

	public void PlayTrack(AudioClip 丕丝丕丗丅丝且丄业, Nullable<float> 一丆专丛七不丈丆丛 = null, bool 丙丝丅上丕丁丟丈丘 = false) { }

	public static void SetBackgroundMusicEnabled(bool 丕丏东丈丘丏东丏一) { }

	public static void SetBackgroundMusicVolume(float 下丕世下丟与丑与丏) { }

	private void Start() { }

	public void StopTrack(Nullable<float> 一丆专丛七不丈丆丛 = null) { }

	private void 丅三万丟丂世丙一不() { }

	private void 丆东与丒三丟不丒七() { }

	[IteratorStateMachine(typeof(丟丆丅丗三三丗丗丆))]
	private IEnumerator 丏丞丌一业丟三三丁(AudioClip 丙不丐丂丙下丘三不, float 一丆专丛七不丈丆丛) { }

	[IteratorStateMachine(typeof(丛与丕丅丅丕一与丝))]
	private IEnumerator 东且丙丒丙丂世丏丟(float 一丆专丛七不丈丆丛) { }

	[IteratorStateMachine(typeof(东上三丕业丅丗丒丞))]
	private IEnumerator 丟七丝下上丗丛丑丕(float 丑丗丛专东丐下专丐, float 下丛丏且丒丕丄丒丕, float 不丅七丞与丕丘丙丐) { }

}
