//Type is in global namespace

internal sealed class WheelSpinnerGacha : WheelSpinnerBase
{
	[CompilerGenerated]
	private sealed class 丝丕下下丂丝丆丕丈 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public WheelSpinnerGacha <>4__this; //Field offset: 0x20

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
		public 丝丕下下丂丝丆丕丈(int <>1__state) { }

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

	[SerializeField]
	private float duration; //Field offset: 0x60
	[SerializeField]
	private float startSpinDelay; //Field offset: 0x64
	[SerializeField]
	private Animation animationPlayer; //Field offset: 0x68
	[SerializeField]
	private string spinAnimationName; //Field offset: 0x70
	[SerializeField]
	private AudioSource audioPlayer; //Field offset: 0x78
	[SerializeField]
	private AudioClip spinSound; //Field offset: 0x80
	[SerializeField]
	private GameObject rewardAnimation; //Field offset: 0x88
	[SerializeField]
	private List<GameObject> disableIfSpin; //Field offset: 0x90
	[SerializeField]
	private List<GameObject> enableIfSpin; //Field offset: 0x98
	private Coroutine 丗一与下丁七丐丄丟; //Field offset: 0xA0

	public WheelSpinnerGacha() { }

	[IteratorStateMachine(typeof(丝丕下下丂丝丆丕丈))]
	private IEnumerator 一三丞下丘丄世丙丂() { }

	private void 丁专专下丏丁丕东专() { }

	internal override void 丄上丘下业丁七专丞() { }

	internal override void 丅丅丆且丛丕与下丛() { }

	internal override void 丝一世丒丈上丟上不(WheelProgressCellView 世丘丂且丄丗一七世) { }

}
