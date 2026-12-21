//Type is in global namespace

public class RandomTimeParticleStarter : MonoBehaviour
{
	internal enum 丈专丏丄与丛丟丞世 : int
	{
		PauseCurrentState = 0,
		ResetToFirstFrame = 1,
		StopAtSpecificFrame = 2,
	}

	[CompilerGenerated]
	private sealed class 与丏丐丘丐丟东丄丅 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public RandomTimeParticleStarter <>4__this; //Field offset: 0x20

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
		public 与丏丐丘丐丟东丄丅(int <>1__state) { }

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

	public ParticleSystem particleSystemToControl; //Field offset: 0x20
	[Header("Delay before starting (range in seconds)")]
	public float startDelayMin; //Field offset: 0x28
	public float startDelayMax; //Field offset: 0x2C
	[Header("Delay before stopping (range in seconds)")]
	public float stopDelayMin; //Field offset: 0x30
	public float stopDelayMax; //Field offset: 0x34
	[Header("Stop options")]
	public 丈专丏丄与丛丟丞世 stopMode; //Field offset: 0x38
	[Header("Stop at Specific Frame (used if StopMode is StopAtSpecificFrame)")]
	[Tooltip("Frame number (starts from 1) to stop the animation")]
	public int targetFrame; //Field offset: 0x3C
	[Tooltip("Total number of frames in Texture Sheet Animation")]
	public int totalAnimationFrames; //Field offset: 0x40
	[Header("Loop Options")]
	[SerializeField]
	[Tooltip("If true - loop the random start-stop process; if false - stop after one iteration")]
	private bool useLoop; //Field offset: 0x44

	public RandomTimeParticleStarter() { }

	private void OnEnable() { }

	[IteratorStateMachine(typeof(与丏丐丘丐丟东丄丅))]
	private IEnumerator 不不丘上上丆万业丏() { }

}
