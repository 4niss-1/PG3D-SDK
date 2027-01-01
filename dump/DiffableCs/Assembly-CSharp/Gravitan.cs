//Type is in global namespace

public class Gravitan : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 丙丘业丛丛专专丝与 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Gravitan <>4__this; //Field offset: 0x20
		public float delay; //Field offset: 0x28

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
		public 丙丘业丛丛专专丝与(int <>1__state) { }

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

	public Vector3 gravitation; //Field offset: 0x20
	[SerializeField]
	private bool instaJump; //Field offset: 0x2C
	[SerializeField]
	private bool changeGravityModifier; //Field offset: 0x2D
	[Range(0.1, 2)]
	[SerializeField]
	private float gravityModifier; //Field offset: 0x30
	[SerializeField]
	private float delayBeforeAddGravitan; //Field offset: 0x34
	private bool 三丗三七丟丁丒丂丐; //Field offset: 0x38
	private bool 丟上丒不丘万丕丙业; //Field offset: 0x39

	public Gravitan() { }

	private void OnTriggerEnter(Collider 世丈与丂丙丟丁丆专) { }

	private void OnTriggerExit(Collider 世丈与丂丙丟丁丆专) { }

	[IteratorStateMachine(typeof(丙丘业丛丛专专丝与))]
	private IEnumerator 一万丘丟不丝七丟丅(float 东丄三丑丁丁丌丏丙) { }

}
