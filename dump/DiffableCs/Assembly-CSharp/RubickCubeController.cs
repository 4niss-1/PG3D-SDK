//Type is in global namespace

public class RubickCubeController : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 丌与与丛丑丕丟业丒 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public RubickCubeController <>4__this; //Field offset: 0x20
		private int <prev>5__2; //Field offset: 0x28
		private int <cur>5__3; //Field offset: 0x2C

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
		public 丌与与丛丑丕丟业丒(int <>1__state) { }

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
	private sealed class 与丕丒七丝丒上专丒 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public RubickCubeController <>4__this; //Field offset: 0x20
		public 世丆丄丁丐下丝丙七 face; //Field offset: 0x28
		private Transform <targetTransform>5__2; //Field offset: 0x30
		private float <duration>5__3; //Field offset: 0x38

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
		public 与丕丒七丝丒上专丒(int <>1__state) { }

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

	internal enum 世丆丄丁丐下丝丙七 : int
	{
		Blue = 0,
		Red = 1,
		Orange = 2,
		Green = 3,
		Violet = 4,
		White = 5,
	}

	[Header("Behavior settings")]
	public Transform BlueLookAt; //Field offset: 0x20
	public Transform RedLookAt; //Field offset: 0x28
	public Transform OrangeLookAt; //Field offset: 0x30
	public Transform GreenLookAt; //Field offset: 0x38
	public Transform VioletLookAt; //Field offset: 0x40
	public Transform WhiteLookAt; //Field offset: 0x48
	public UnityEvent onBlue; //Field offset: 0x50
	public UnityEvent onRed; //Field offset: 0x58
	public UnityEvent onOrange; //Field offset: 0x60
	public UnityEvent onGreen; //Field offset: 0x68
	public UnityEvent onViolet; //Field offset: 0x70
	public UnityEvent onWhite; //Field offset: 0x78
	[Header("Random behaviour settings")]
	public bool enableRandom; //Field offset: 0x80
	public float intervalBetweenConstructions; //Field offset: 0x84
	private IEnumerator 丙丟丄丅丄丐丁与丏; //Field offset: 0x88
	public Transform Center; //Field offset: 0x90
	public float rotationDuration; //Field offset: 0x98

	public RubickCubeController() { }

	public void ConstructFace(世丆丄丁丐下丝丙七 一丁丘且丏业丆丗丆) { }

	private void OnDisable() { }

	private void OnEnable() { }

	[IteratorStateMachine(typeof(丌与与丛丑丕丟业丒))]
	public IEnumerator RandomRoutine() { }

	[IteratorStateMachine(typeof(与丕丒七丝丒上专丒))]
	private IEnumerator 丁世丑丗七七一世丟(世丆丄丁丐下丝丙七 一丁丘且丏业丆丗丆) { }

}
