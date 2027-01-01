namespace Rilisoft;

public class WindowAnimatorSlave : MonoBehaviour, 一丐丙丂一丛丟万且
{
	[CompilerGenerated]
	private sealed class 丄丗丁丅丙业与丄一 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public WindowAnimatorSlave <>4__this; //Field offset: 0x20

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
		public 丄丗丁丅丙业与丄一(int <>1__state) { }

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
	private FogSettings _fogSettings; //Field offset: 0x20
	private WindowAnimator 丕专丙与丅丌世丛专; //Field offset: 0x28
	[SerializeField]
	private UIViewport uiCameraScaler; //Field offset: 0x30

	public WindowAnimatorSlave() { }

	public void AnimationStarting(WindowAnimator 丕上丅业三丂一丈丕) { }

	public void AnimationStopped() { }

	[IteratorStateMachine(typeof(丄丗丁丅丙业与丄一))]
	private IEnumerator 丝万专丗丗业丁丂丑() { }

}
