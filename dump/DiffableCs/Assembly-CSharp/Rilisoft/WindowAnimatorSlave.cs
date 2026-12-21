namespace Rilisoft;

public class WindowAnimatorSlave : MonoBehaviour, 丒丝丗丕下专丞丘丄
{
	[CompilerGenerated]
	private sealed class 与丙丛且不上丑不三 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public WindowAnimatorSlave <>4__this; //Field offset: 0x20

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
		public 与丙丛且不上丑不三(int <>1__state) { }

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
	private FogSettings _fogSettings; //Field offset: 0x20
	private WindowAnimator 下丏东丗与丈丈一丈; //Field offset: 0x28
	[SerializeField]
	private UIViewport uiCameraScaler; //Field offset: 0x30

	public WindowAnimatorSlave() { }

	public override void AnimationStarting(WindowAnimator 丛丙丛丝丕丙丘七三) { }

	public override void AnimationStopped() { }

	[IteratorStateMachine(typeof(与丙丛且不上丑不三))]
	private IEnumerator 丏丟丐丟专丞丁丂三() { }

}
