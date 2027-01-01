//Type is in global namespace

internal sealed class WheelSpinnerWithLactCellCheck : WheelSpinnerBase
{
	[CompilerGenerated]
	private sealed class 丕丒丌丆丞世丆与丟 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public WheelSpinnerWithLactCellCheck <>4__this; //Field offset: 0x20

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
		public 丕丒丌丆丞世丆与丟(int <>1__state) { }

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
	private float lastCellAnimationDuration; //Field offset: 0x64
	[SerializeField]
	private float startSpinDelay; //Field offset: 0x68
	[SerializeField]
	private Animator animator; //Field offset: 0x70
	[SerializeField]
	private string spinAnimationName; //Field offset: 0x78
	[SerializeField]
	private string lastCellAnimationName; //Field offset: 0x80
	[SerializeField]
	private AudioSource audioPlayer; //Field offset: 0x88
	[SerializeField]
	private AudioClip spinSound; //Field offset: 0x90
	[SerializeField]
	private AudioClip lastCellAnimationSound; //Field offset: 0x98
	[SerializeField]
	private GameObject rewardAnimation; //Field offset: 0xA0
	[SerializeField]
	private List<GameObject> disableIfSpin; //Field offset: 0xA8
	[SerializeField]
	private List<GameObject> enableIfSpin; //Field offset: 0xB0
	private WheelProgressCellView 世丘丂且丄丗一七世; //Field offset: 0xB8
	private Coroutine 丗一与下丁七丐丄丟; //Field offset: 0xC0

	public WheelSpinnerWithLactCellCheck() { }

	[IteratorStateMachine(typeof(丕丒丌丆丞世丆与丟))]
	private IEnumerator 一三丞下丘丄世丙丂() { }

	private void 丁专专下丏丁丕东专() { }

	internal override void 丄上丘下业丁七专丞() { }

	internal override void 丅丅丆且丛丕与下丛() { }

	internal override void 专丐三丅上丘丕丛不() { }

	internal override void 丝一世丒丈上丟上不(WheelProgressCellView 世丘丂且丄丗一七世) { }

}
