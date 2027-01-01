//Type is in global namespace

public class SpeedrunTrackController : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 业丈丞世丁丗丏丅丝 : IEnumerator<object>, IEnumerator, IDisposable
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
		public 业丈丞世丁丗丏丅丝(int <>1__state) { }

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

	internal static SpeedrunTrackController 丆丐丗丘与丒丟丛万; //Field offset: 0x0
	internal const int 丌东丑三一丏一丈丏; //Field offset: 0x0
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
	private List<List<List<SpeedrunTrackPart>>>[] 丟丗与丂东丐丁丟专; //Field offset: 0x60
	private List<SpeedrunTrackPart> 丈丑且世一一七业丛; //Field offset: 0x68
	private int 一七丐上丛下丟丂万; //Field offset: 0x70
	private int 丒丆丟丈丏丁世东丄; //Field offset: 0x74
	private int 丞世上丐丌丒专丙专; //Field offset: 0x78
	private 七丌丌丌丝东万丗丒 不丝丕丐一丌业万丆; //Field offset: 0x80
	private float 一丈丘丘丒丛丙丈万; //Field offset: 0x88
	private float 七丒不丏丄七丕丛丕; //Field offset: 0x8C
	public float startPlayerSpeed; //Field offset: 0x90
	public float distanceToAddSpeed; //Field offset: 0x94
	public float playerAddSpeed; //Field offset: 0x98
	public AudioClip shieldBreakSound; //Field offset: 0xA0
	[HideInInspector]
	public float currentPlayerSpeed; //Field offset: 0xA8
	[HideInInspector]
	public bool runStarted; //Field offset: 0xAC
	private bool 专业丐丙上丛丙上丗; //Field offset: 0xAD
	private bool 丅丒专下丛不上丌丝; //Field offset: 0xAE
	private bool 专丕丄且丁丂丟且三; //Field offset: 0xAF
	public float goTimer; //Field offset: 0xB0
	private float 丄上丕上丆三丒丆丗; //Field offset: 0xB4
	private float 万东丙丘丁丄丆丕七; //Field offset: 0xB8
	[HideInInspector]
	public bool isShowGo; //Field offset: 0xBC
	private bool 与丏丙丄一丅不上丑; //Field offset: 0xBD

	public bool 丆不丗丆且丈丑丗丌
	{
		 get { } //Length: 79
	}

	public bool 丐丗丞业七丕丄丁专
	{
		 get { } //Length: 53
	}

	private float 丕丙丄丟丈且万丈丛
	{
		 get { } //Length: 32
		 set { } //Length: 33
	}

	public bool 世东丏且下丐业业世
	{
		 get { } //Length: 208
	}

	public bool 丞与七丝七丁丌一业
	{
		 get { } //Length: 23
	}

	public SpeedrunTrackController() { }

	public void ApplyDeathColliderShield() { }

	private void Awake() { }

	public void ChangeControlScheme(bool 万丌丒丁丕丞丏丌丞) { }

	public bool get_canBuyShield() { }

	public bool get_canRespawn() { }

	public bool get_canUseJoystick() { }

	public bool get_showSafeZone() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void ResetRun() { }

	public void TryBuyShield() { }

	private void Update() { }

	private void 一丙丛丒丐且上七丑() { }

	private void 七丏丅丈与丞万且万() { }

	private float 丄丏不下丗丟丝与丕() { }

	private SpeedrunTrackPart 丅专万东丆七专下上() { }

	private void 丆丑世丞丐丛七且丆(float 丁丗世下七丒丑丏丒) { }

	private void 万丆丄丈专丝丑业丘(丈丆丈丂且丟丘丆三 丂丈丙丞丌专丏一丌, 丞下与上丞丗丞丙业 丟丝丛上丑不丛丒业) { }

	[CompilerGenerated]
	private void 万丙世三不丝丟不一() { }

	private void 上丗专丘丁不丐七丞(Vector3 丘丘丒下且七下丄丁) { }

	private void 丌丂丗丘三丑丆世丗(SpeedrunTrackPart 不丅丁丅丞丏丆下世) { }

	private SpeedrunTrackPart 丏与世丟三上丁丄丕() { }

	private void 丑丏与一丆三丑丘三() { }

	[IteratorStateMachine(typeof(业丈丞世丁丗丏丅丝))]
	private IEnumerator 专丛不与与丘丒且万(float 业丅丆丟丐丐丛丝丆, Vector3 业上丘丏丕不下上丆) { }

	private SpeedrunTrackPart 丗不丁丐丂下丒上丆() { }

	private SpeedrunTrackPart 世丗与与丟丄丐丂专(一业丁下丝万丘丏丄 丝下专丂下与丛东丏, int 丘东丆丐丐与三业丗, int 丁丌丁丌与丝丟丅东) { }

}
