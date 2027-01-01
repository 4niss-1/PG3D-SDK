//Type is in global namespace

public class TargetScanner : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 丄丅世丝丛丞与丙丄 : IEnumerable<object>, IEnumerable, IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public TargetScanner <>4__this; //Field offset: 0x28
		private WaitForSeconds <wfs>5__2; //Field offset: 0x30
		private GameObject <closestTargetObj>5__3; //Field offset: 0x38
		private float <closestTarget>5__4; //Field offset: 0x40
		private IEnumerator<Transform> <>7__wrap4; //Field offset: 0x48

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
		public 丄丅世丝丛丞与丙丄(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

		private void 丝丁下丗东丅丆业丘() { }

	}

	public float DetectRadius; //Field offset: 0x20
	public Transform LookPoint; //Field offset: 0x28
	public bool SkipCheckVisible; //Field offset: 0x30
	[三且丅丄专丈且丂丂]
	internal GameObject 一上丛丆丅丈业丁丐; //Field offset: 0x38
	[Range(0, 2)]
	public float UpdateFrequency; //Field offset: 0x40

	public TargetScanner() { }

	internal void 且丒丛东丒不东下丗() { }

	[IteratorStateMachine(typeof(丄丅世丝丛丞与丙丄))]
	private IEnumerable 丙世丑丝上丒专丛丙() { }

}
