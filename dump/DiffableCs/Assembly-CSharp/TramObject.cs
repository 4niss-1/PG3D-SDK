//Type is in global namespace

public class TramObject : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 万丛丑丂丗万丛世丐 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public TramObject <>4__this; //Field offset: 0x20
		public float newHealth; //Field offset: 0x28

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
		public 万丛丑丂丗万丛世丐(int <>1__state) { }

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

	[HideInInspector]
	public float allPathProgress; //Field offset: 0x20
	public float wheelsSpeed; //Field offset: 0x24
	[HideInInspector]
	public float[] forwardSpeed; //Field offset: 0x28
	[HideInInspector]
	public float backwardSpeed; //Field offset: 0x30
	public float accelerationSpeed; //Field offset: 0x34
	public bool isMoving; //Field offset: 0x38
	public bool movingBackward; //Field offset: 0x39
	private int 丂世丐丛丒丛丞业丌; //Field offset: 0x3C
	public float startRotateDist; //Field offset: 0x40
	public PlatformController tramPlatform; //Field offset: 0x48
	public Transform ramPoint; //Field offset: 0x50
	private float 丌丆专一上丏下丂丙; //Field offset: 0x58
	private float 丟专丗七丝与丗丐丞; //Field offset: 0x5C
	public Bounds detectBound; //Field offset: 0x60
	public Animation _animation; //Field offset: 0x78
	public AudioClip startMoveSound; //Field offset: 0x80
	public AudioClip stopMoveSound; //Field offset: 0x88
	public AudioClip startAttackSound; //Field offset: 0x90
	public AudioClip attackSound; //Field offset: 0x98
	public GameObject moveSoundGameObject; //Field offset: 0xA0
	private AudioSource 与丈丛丆东丐丂丌世; //Field offset: 0xA8
	private bool 丌丆专一丙丌丏且一; //Field offset: 0xB0
	private float 丝丐专丈与业丑不万; //Field offset: 0xB4
	private bool 丘上七专丘丗丏丂丐; //Field offset: 0xB8
	private float 世丅丅下丘万丐下丂; //Field offset: 0xBC
	private bool 东丛丟专丆丘丌丙丁; //Field offset: 0xC0
	private bool 三丘三世且与丙专一; //Field offset: 0xC1
	private float 丅专三丆丈丄丆与七; //Field offset: 0xC4
	private bool 专且丞丈丌丝万丏丁; //Field offset: 0xC8
	private bool 业丆丂丑丏万丛不丕; //Field offset: 0xC9
	private float 丒丘丘丛丄丙丈七丘; //Field offset: 0xCC
	private float 丘丌丈丙丟一不与与; //Field offset: 0xD0

	public float 丒一丌不一丝丅丝一
	{
		 get { } //Length: 132
	}

	public TramObject() { }

	[IteratorStateMachine(typeof(万丛丑丂丗万丛世丐))]
	public IEnumerator AttackGate(float 丂一上丘与丑三丕丏) { }

	private void Awake() { }

	public void CorrectProgress(float 丝业丙丁丗丄丕丄丏) { }

	public float get_tramDamage() { }

	public bool IsMovingBack() { }

	public bool IsMovingForward() { }

	public void Reset() { }

	public void SetMoving(bool 三万丈丆丕丒丛上丗, bool 万丐万七东丟丄且丂, int 丂世丐丛丒丛丞业丌) { }

	public void SetProgress(float 丝业丙丁丗丄丕丄丏) { }

	private void Start() { }

	private void Update() { }

	private void 一下三且丗丒业下丌() { }

	private void 丗上下万不丛三丅七() { }

	private void 且专丆丅万丆业下丈() { }

	private void 丘丑丆世丝丏丗专丐() { }

	private void 丝丒下丞且且一丏丅() { }

	private void 丞丄丄丒丏专丏与丗() { }

}
