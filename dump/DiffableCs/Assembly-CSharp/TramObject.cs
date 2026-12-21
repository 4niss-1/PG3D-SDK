//Type is in global namespace

public class TramObject : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 丗丞丈丕上丈丟丕万 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public TramObject <>4__this; //Field offset: 0x20
		public float newHealth; //Field offset: 0x28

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
		public 丗丞丈丕上丈丟丕万(int <>1__state) { }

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

	[HideInInspector]
	public float allPathProgress; //Field offset: 0x20
	public float wheelsSpeed; //Field offset: 0x24
	[HideInInspector]
	public Single[] forwardSpeed; //Field offset: 0x28
	[HideInInspector]
	public float backwardSpeed; //Field offset: 0x30
	public float accelerationSpeed; //Field offset: 0x34
	public bool isMoving; //Field offset: 0x38
	public bool movingBackward; //Field offset: 0x39
	private int 下不丐丄丌丑丆丐一; //Field offset: 0x3C
	public float startRotateDist; //Field offset: 0x40
	public PlatformController tramPlatform; //Field offset: 0x48
	public Transform ramPoint; //Field offset: 0x50
	private float 丁丌丙丑丝丑且丒丙; //Field offset: 0x58
	private float 丑丕丌丘不不丑三丐; //Field offset: 0x5C
	public Bounds detectBound; //Field offset: 0x60
	public Animation _animation; //Field offset: 0x78
	public AudioClip startMoveSound; //Field offset: 0x80
	public AudioClip stopMoveSound; //Field offset: 0x88
	public AudioClip startAttackSound; //Field offset: 0x90
	public AudioClip attackSound; //Field offset: 0x98
	public GameObject moveSoundGameObject; //Field offset: 0xA0
	private AudioSource 丗不丞专丝世丟丆丞; //Field offset: 0xA8
	private bool 丒丗丆丏丁丙专丂世; //Field offset: 0xB0
	private float 丞丛世丈一且丞丛丑; //Field offset: 0xB4
	private bool 丐丞且丏丗丝世万丞; //Field offset: 0xB8
	private float 丅丕丂丝丛丐丙业丁; //Field offset: 0xBC
	private bool 丘丝下不且一上丌丆; //Field offset: 0xC0
	private bool 三丅丈不丌丘丙且丙; //Field offset: 0xC1
	private float 丛丒专上丈专丑丆丐; //Field offset: 0xC4
	private bool 丏与专东不专三丙丗; //Field offset: 0xC8
	private bool 专丟丟丛丟专丂不七; //Field offset: 0xC9
	private float 丑且丐专丒丈丂丝专; //Field offset: 0xCC
	private float 三丂丕丒与万一万丟; //Field offset: 0xD0

	public float 丒不上上专专东丗三
	{
		 get { } //Length: 132
	}

	public TramObject() { }

	[IteratorStateMachine(typeof(丗丞丈丕上丈丟丕万))]
	public IEnumerator AttackGate(float 丅丆七世不丝丁丝丂) { }

	private void Awake() { }

	public void CorrectProgress(float 丟丁丆丗丆丂丆与丐) { }

	public float get_tramDamage() { }

	public bool IsMovingBack() { }

	public bool IsMovingForward() { }

	public void Reset() { }

	public void SetMoving(bool 万丆丑丐丐丆丌丐丛, bool 丅丕丝丅丕丄下丂丘, int 下不丐丄丌丑丆丐一) { }

	public void SetProgress(float 丟丁丆丗丆丂丆与丐) { }

	private void Start() { }

	private void Update() { }

	private void 丆丆丑丑丄业丅业丞() { }

	private void 丆丐丒丙丌不丅丄不() { }

	private void 丈下丑且丂丘丘丛丗() { }

	private void 三与丅与与世丆丌业() { }

	private void 世三丌下丑丕一东七() { }

	private void 业丒丌且业且且且丕() { }

}
