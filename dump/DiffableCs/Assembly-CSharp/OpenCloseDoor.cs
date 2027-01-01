//Type is in global namespace

internal class OpenCloseDoor : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 丗东丕上丅七丑丗丒 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public OpenCloseDoor <>4__this; //Field offset: 0x20
		private float <currentDeltaTime>5__2; //Field offset: 0x28
		private Vector3 <startPosition>5__3; //Field offset: 0x2C
		private Quaternion <startRotation>5__4; //Field offset: 0x38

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
		public 丗东丕上丅七丑丗丒(int <>1__state) { }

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

	[CompilerGenerated]
	private sealed class 丘业业丁下七丕丘丝 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public OpenCloseDoor <>4__this; //Field offset: 0x20
		private float <currentDeltaTime>5__2; //Field offset: 0x28
		private Vector3 <startPosition>5__3; //Field offset: 0x2C
		private Quaternion <startRotation>5__4; //Field offset: 0x38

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
		public 丘业业丁下七丕丘丝(int <>1__state) { }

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
	private float 丄下丁丛世下丘与万; //Field offset: 0x60
	[SerializeField]
	private AudioSource myAudio; //Field offset: 0x68
	[SerializeField]
	private AudioClip openSound; //Field offset: 0x70
	[SerializeField]
	private AudioClip closeSound; //Field offset: 0x78
	private Coroutine 一丁丐丏丙丛丘下丒; //Field offset: 0x80
	private Coroutine 丁七丙业东三丕与上; //Field offset: 0x88

	public OpenCloseDoor() { }

	private void Awake() { }

	public void StartCloseDoor(bool 与丌不丏下不三丙丙 = false) { }

	public void StartOpenDoor() { }

	[IteratorStateMachine(typeof(丗东丕上丅七丑丗丒))]
	private IEnumerator 一不一丈丟三丌丒一() { }

	private void 丅丌上与丐丅丞一万() { }

	private void 丅丌丘丏丑丟万丆丞() { }

	[IteratorStateMachine(typeof(丘业业丁下七丕丘丝))]
	private IEnumerator 丐丐世丂东丈丗一与() { }

}
