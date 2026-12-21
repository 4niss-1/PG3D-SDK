//Type is in global namespace

internal class OpenCloseDoor : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 丅丛万三丙丏丂七与 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public OpenCloseDoor <>4__this; //Field offset: 0x20
		private float <currentDeltaTime>5__2; //Field offset: 0x28
		private Vector3 <startPosition>5__3; //Field offset: 0x2C
		private Quaternion <startRotation>5__4; //Field offset: 0x38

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
		public 丅丛万三丙丏丂七与(int <>1__state) { }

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

	[CompilerGenerated]
	private sealed class 丒一东丑丄丁丛丌丑 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public OpenCloseDoor <>4__this; //Field offset: 0x20
		private float <currentDeltaTime>5__2; //Field offset: 0x28
		private Vector3 <startPosition>5__3; //Field offset: 0x2C
		private Quaternion <startRotation>5__4; //Field offset: 0x38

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
		public 丒一东丑丄丁丛丌丑(int <>1__state) { }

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
	private Vector3 _openPositionDoor; //Field offset: 0x20
	[SerializeField]
	private Vector3 _closePositionDoor; //Field offset: 0x2C
	[SerializeField]
	private bool calculateRotation; //Field offset: 0x38
	[SerializeField]
	private Quaternion _openRotationDoor; //Field offset: 0x3C
	[SerializeField]
	private Quaternion _closeRotationDoor; //Field offset: 0x4C
	[SerializeField]
	private float _deltaTime; //Field offset: 0x5C
	private float 丑世下丛丆丟丘七一; //Field offset: 0x60
	[SerializeField]
	private AudioSource myAudio; //Field offset: 0x68
	[SerializeField]
	private AudioClip openSound; //Field offset: 0x70
	[SerializeField]
	private AudioClip closeSound; //Field offset: 0x78
	private Coroutine 丂且丙丏七不丐东丘; //Field offset: 0x80
	private Coroutine 丌七丈一东丂丑上丘; //Field offset: 0x88

	public OpenCloseDoor() { }

	private void Awake() { }

	public void StartCloseDoor(bool 丝丟丘丙丗丕丛与丙 = false) { }

	public void StartOpenDoor() { }

	[IteratorStateMachine(typeof(丒一东丑丄丁丛丌丑))]
	private IEnumerator 丆丂三丘丟且丏万丘() { }

	private void 丑丒丁丂丌下丙下七() { }

	private void 丒丂且丂丕丑一万丑() { }

	[IteratorStateMachine(typeof(丅丛万三丙丏丂七与))]
	private IEnumerator 丛丂业万丌丁丈不丝() { }

}
