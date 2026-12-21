//Type is in global namespace

public class SpeedrunTrackController : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 一丙丑且丌丈三且丁 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public float yPos; //Field offset: 0x20
		public Vector3 point; //Field offset: 0x24
		public SpeedrunTrackController <>4__this; //Field offset: 0x30
		private Player_move_c <player>5__2; //Field offset: 0x38
		private bool <moveToPoint>5__3; //Field offset: 0x40
		private bool <reachedHigh>5__4; //Field offset: 0x41
		private Vector3 <velocity>5__5; //Field offset: 0x44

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
		public 一丙丑且丌丈三且丁(int <>1__state) { }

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

	internal static SpeedrunTrackController 三丄丌丛丏丅与丗丏; //Field offset: 0x0
	internal const int 与一万丄七丄专业且; //Field offset: 0x0
	public int visiblePartsCount; //Field offset: 0x20
	public int visibleCenter; //Field offset: 0x24
	public int partsBeforeHard; //Field offset: 0x28
	public int partsBeforeFullHard; //Field offset: 0x2C
	public int chanceToSpawnHard; //Field offset: 0x30
	public int safeZoneDistance; //Field offset: 0x34
	public float distanceToGetCoin; //Field offset: 0x38
	public SpeedrunTrackPart[] allParts; //Field offset: 0x40
	public SpeedrunTrackPart[] tutorialParts; //Field offset: 0x48
	public Transform startTrackPoint; //Field offset: 0x50
	public GameObject followPlayerGO; //Field offset: 0x58
	private List<List`1<List`1<SpeedrunTrackPart>>>[] 丈丅万丒丝丗不丗丘; //Field offset: 0x60
	private List<SpeedrunTrackPart> 丅且丛丛丟东丄不丂; //Field offset: 0x68
	private int 丑七丛专丕丝下丞业; //Field offset: 0x70
	private int 丛万丒丐丂丙丌丐丙; //Field offset: 0x74
	private int 万业丗丕丕东丂丘丑; //Field offset: 0x78
	private 丟丞专丕丕与三三业 东丑上丌丕丙万不丘; //Field offset: 0x80
	private float 丙丏丈丛丌丅丕七东; //Field offset: 0x88
	private float 丝与丂东丛万丗三东; //Field offset: 0x8C
	public float startPlayerSpeed; //Field offset: 0x90
	public float distanceToAddSpeed; //Field offset: 0x94
	public float playerAddSpeed; //Field offset: 0x98
	public AudioClip shieldBreakSound; //Field offset: 0xA0
	[HideInInspector]
	public float currentPlayerSpeed; //Field offset: 0xA8
	[HideInInspector]
	public bool runStarted; //Field offset: 0xAC
	private bool 三与下丞不丘七丛丟; //Field offset: 0xAD
	private bool 丈万丛与丟丂丈上下; //Field offset: 0xAE
	private bool 与丐不丄丛丝东世丟; //Field offset: 0xAF
	public float goTimer; //Field offset: 0xB0
	private float 丑丛丈业丄不三丗丑; //Field offset: 0xB4
	private float 世且丟万丁丘且丂三; //Field offset: 0xB8
	[HideInInspector]
	public bool isShowGo; //Field offset: 0xBC
	private bool 丕丁丙丆下丂下丛丛; //Field offset: 0xBD

	public bool 下丕业丌丄丒丄专世
	{
		 get { } //Length: 208
	}

	private float 丐一丐丏万丞丞丄丄
	{
		private get { } //Length: 32
		private set { } //Length: 33
	}

	public bool 丕一不丆丈一三丅丅
	{
		 get { } //Length: 23
	}

	public bool 丘丟专丅七七不丄三
	{
		 get { } //Length: 53
	}

	public bool 业与丒下丗丏丆一丒
	{
		 get { } //Length: 79
	}

	public SpeedrunTrackController() { }

	public void ApplyDeathColliderShield() { }

	private void Awake() { }

	public void ChangeControlScheme(bool 丅丑丗丌丆三业丑丙) { }

	public bool get_canBuyShield() { }

	public bool get_canRespawn() { }

	public bool get_canUseJoystick() { }

	public bool get_showSafeZone() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void ResetRun() { }

	public void TryBuyShield() { }

	private void Update() { }

	[CompilerGenerated]
	private void 上丏与三丙丒上丆丒() { }

	private void 不丄与三丒东丗丞丅() { }

	private SpeedrunTrackPart 不不丂丐丅丙丙丞丏() { }

	private void 与丁丕丂下丏丕丏万(Vector3 七万丁丞丒丒丘丛万) { }

	private void 与业七丁一丗丞且丝() { }

	[IteratorStateMachine(typeof(一丙丑且丌丈三且丁))]
	private IEnumerator 丒一丝丕三与丘丒业(float 丈丒三丅丛丝丝丄丂, Vector3 丟上下不一业东万上) { }

	private SpeedrunTrackPart 丒丙丒不丕不丞丝丙() { }

	private void 丗专专丙专丘丕一丛(不丐丕丌丑丕万东丈 丌且丁丘丈丗丅丒丅, 丘且丄丗三万丘丑丗 丑丈丈丂丄丟东丁丄) { }

	private SpeedrunTrackPart 且丙世丞专丈丗三世(与三世东与不上丑丆 丟丆丆丐丝丙万丑且, int 丞业丄业丅丘丕丈丌, int 业丅丏丅与丁丝下东) { }

	private void 世专东丞七丘一业东(float 丒丂丐丘丂三丅丐丕) { }

	private SpeedrunTrackPart 世丕丈丆业丄丏丕丂() { }

	private void 丘丛上丅丝一业不丏() { }

	private void 东三七专与专专丄一(SpeedrunTrackPart 与丞上丅一丕七丁丟) { }

	private float 东丝丁下丘一丈三世() { }

}
