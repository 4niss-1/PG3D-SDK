//Type is in global namespace

public class InGameGUIPart_ArmRace : InGameGUIPartContainer
{
	[CompilerGenerated]
	private sealed class 上专丒三丛丐丕丝不 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public InGameGUIPart_ArmRace <>4__this; //Field offset: 0x20
		private float <moveBack>5__2; //Field offset: 0x28
		private float <timeBetweenLoadouts>5__3; //Field offset: 0x2C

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
		public 上专丒三丛丐丕丝不(int <>1__state) { }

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
	private UILabel playerLevelLabel; //Field offset: 0x28
	[SerializeField]
	private UILabel bestEnemyPlaceLabel; //Field offset: 0x30
	[SerializeField]
	private UILabel bestEnemyLevelLabel; //Field offset: 0x38
	[SerializeField]
	private GameObject crownPlayer; //Field offset: 0x40
	[SerializeField]
	private GameObject crownEnemy; //Field offset: 0x48
	[SerializeField]
	private GameObject leaderObj; //Field offset: 0x50
	[SerializeField]
	private GameObject secondPlaceObj; //Field offset: 0x58
	[SerializeField]
	private UITextureMasked prevWeaponIcon; //Field offset: 0x60
	[SerializeField]
	private GameObject prevWeaponSlot; //Field offset: 0x68
	[SerializeField]
	private UILabel prevWeaponLevelLabel; //Field offset: 0x70
	[SerializeField]
	private UITextureMasked curWeaponIcon; //Field offset: 0x78
	[SerializeField]
	private GameObject curWeaponSlot; //Field offset: 0x80
	[SerializeField]
	private UILabel curWeaponLevelLabel; //Field offset: 0x88
	[SerializeField]
	private UITextureMasked nextWeaponIcon; //Field offset: 0x90
	[SerializeField]
	private GameObject nextWeaponSlot; //Field offset: 0x98
	[SerializeField]
	private UILabel nextWeaponLevelLabel; //Field offset: 0xA0
	[SerializeField]
	private UILabel curWeaponAmmo; //Field offset: 0xA8
	[SerializeField]
	private GameObject eventGunPlash; //Field offset: 0xB0
	[SerializeField]
	private UILabel curWeaponNameLabel; //Field offset: 0xB8
	public List<ArmRaceGunCell> cells; //Field offset: 0xC0
	[SerializeField]
	private GameObject gunsScroll; //Field offset: 0xC8
	[SerializeField]
	private GameObject gunCellStock; //Field offset: 0xD0
	[SerializeField]
	private WidgetLayout nameWidgetLayout; //Field offset: 0xD8
	public Vector3 startLocalMainGunPos; //Field offset: 0xE0
	public float gunCellXstep; //Field offset: 0xEC
	public float gunCellDistToDelete; //Field offset: 0xF0
	[SerializeField]
	private GameObject gunsPanel; //Field offset: 0xF8
	private Vector3 丄丅不丑专丂下丙业; //Field offset: 0x100
	[SerializeField]
	private SimpleTweenePlayer myPlayerFinal; //Field offset: 0x110
	private bool 下丏丟丕专丄丆七丘; //Field offset: 0x118
	[SerializeField]
	private SimpleTweenePlayer enemyPlayerFinal; //Field offset: 0x120
	private bool 丆一且丟丒丙丁不丈; //Field offset: 0x128
	private AudioSource 上且丑丛三不东丂七; //Field offset: 0x130
	[SerializeField]
	private AudioClip soundKill; //Field offset: 0x138
	[SerializeField]
	private AudioClip soundChangeWeapon; //Field offset: 0x140
	[SerializeField]
	private GameObject sampleTween; //Field offset: 0x148
	[SerializeField]
	private List<ArmRaceKillTweener> tweens; //Field offset: 0x150
	[SerializeField]
	private UIGrid tweensGrid; //Field offset: 0x158

	private bool 丌丟丗丒七丛丅不三
	{
		 get { } //Length: 451
	}

	public InGameGUIPart_ArmRace() { }

	private void Awake() { }

	private void OnDestroy() { }

	private void Start() { }

	private void Update() { }

	private void 一丘七万丕专万下万() { }

	private void 丏丝丗一七世上七三() { }

	private void 专丏丄丝丝丆丅丗丐(int 丛世一世丟丈丙丗一) { }

	[IteratorStateMachine(typeof(上专丒三丛丐丕丝不))]
	private IEnumerator 且专丄丁丑丙万丒丑() { }

	private void 丛丗丈丈丝丗丝东丒() { }

	private bool 东丑一业三万丟丕且() { }

	private void 丝丘与上东丞不一丕(int 业丂丟丂业万丞一且) { }

}
