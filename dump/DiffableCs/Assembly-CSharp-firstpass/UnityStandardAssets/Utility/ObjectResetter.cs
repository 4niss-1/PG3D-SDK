namespace UnityStandardAssets.Utility;

public class ObjectResetter : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <ResetCoroutine>d__6 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public float delay; //Field offset: 0x20
		public ObjectResetter <>4__this; //Field offset: 0x28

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
		public <ResetCoroutine>d__6(int <>1__state) { }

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

	private Vector3 originalPosition; //Field offset: 0x20
	private Quaternion originalRotation; //Field offset: 0x2C
	private List<Transform> originalStructure; //Field offset: 0x40
	private Rigidbody Rigidbody; //Field offset: 0x48

	public ObjectResetter() { }

	public void DelayedReset(float delay) { }

	[IteratorStateMachine(typeof(<ResetCoroutine>d__6))]
	public IEnumerator ResetCoroutine(float delay) { }

	private void Start() { }

}
