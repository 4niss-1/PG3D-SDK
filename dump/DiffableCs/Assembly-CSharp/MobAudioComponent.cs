//Type is in global namespace

internal sealed class MobAudioComponent : PGBehaviour
{
	[CompilerGenerated]
	private sealed class 丒丝丘丐业万丏丒上 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public MobAudioComponent <>4__this; //Field offset: 0x20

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
		public 丒丝丘丐业万丏丒上(int <>1__state) { }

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

	[SerializeField]
	private AudioSource audioSource; //Field offset: 0x50
	[SerializeField]
	private AudioClip idleSound; //Field offset: 0x58
	[SerializeField]
	private bool randomPauseInIdleSound; //Field offset: 0x60
	[SerializeField]
	private float minTimePause; //Field offset: 0x64
	[SerializeField]
	private float maxTimePause; //Field offset: 0x68
	private float 丛丏丐三下与丞丌与; //Field offset: 0x6C
	private float 与七与丁业丗丏丝与; //Field offset: 0x70
	[SerializeField]
	private bool idleSoundIsStepSound; //Field offset: 0x74
	[SerializeField]
	private AudioClip stepSound; //Field offset: 0x78
	[SerializeField]
	private AudioClip attackSound; //Field offset: 0x80
	[SerializeField]
	private AudioClip takeDamageSound; //Field offset: 0x88
	[SerializeField]
	private AudioClip deathSound; //Field offset: 0x90
	[SerializeField]
	private AudioClip voiceSound; //Field offset: 0x98
	private bool 丈丆业上丗丌丄丌业; //Field offset: 0xA0
	private float 且不万东丆丒丝下丛; //Field offset: 0xA4

	public MobAudioComponent() { }

	public void PlayVoiceSound() { }

	private void Start() { }

	private void 丁世丒不业丞一丑丛() { }

	[IteratorStateMachine(typeof(丒丝丘丐业万丏丒上))]
	private IEnumerator 丁丝东一万丁丐一与() { }

	private void 丄丛下丆丙业业与丆(AudioClip 与下丂丅丛世丒丝丆) { }

	private void 与丐专丅世丟丂且世(AudioClip 与下丂丅丛世丒丝丆) { }

	internal void 与丟丕丛上丕丙丛丕() { }

	private bool 世专东丗丛万且世东() { }

	internal void 业丑三丆七丂丞专丌() { }

	internal void 丝丙上丕丞业丁且丗() { }

}
