//Type is in global namespace

public class CampaignBuildController : PGBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<CampaignBuildArea, bool> <>9__24_1; //Field offset: 0x8
		public static Action <>9__27_0; //Field offset: 0x10
		public static Func<CampaignBuildArea, bool> <>9__31_0; //Field offset: 0x18
		public static Func<CampaignBuildArea, bool> <>9__32_0; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		internal bool 丅世专丙世三三丐丏(CampaignBuildArea x) { }

		internal bool 丈上一丂万三丌丝丅(CampaignBuildArea x) { }

		internal bool 丈丐丂与七丟丗丝丘(CampaignBuildArea x) { }

		internal void 丌丁丟丟专不丐丂七() { }

	}

	[CompilerGenerated]
	private sealed class 丆丒一丏丘丛丕丙专 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public CampaignBuildController <>4__this; //Field offset: 0x20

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
		public 丆丒一丏丘丛丕丙专(int <>1__state) { }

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
	private sealed class 下丏丗丂丟丘万丅丁
	{
		public CampaignBuildArea buildArea; //Field offset: 0x10
		public BuildingUI label; //Field offset: 0x18

		public 下丏丗丂丟丘万丅丁() { }

		internal void 不丘一下丘丄丑与丅(string text) { }

	}

	[CompilerGenerated]
	private sealed class 丛万七丒丗与不丝丒 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public CampaignBuildController <>4__this; //Field offset: 0x20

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
		public 丛万七丒丗与不丝丒(int <>1__state) { }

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

	private const string 丁下丛七丑丄丅专万; //Field offset: 0x0
	[SerializeField]
	private CampaignBuildSettings _campaignBuildSettings; //Field offset: 0x50
	[SerializeField]
	private CampaignBase _campaignBase; //Field offset: 0x58
	[SerializeField]
	private BossController _bossController; //Field offset: 0x60
	[SerializeField]
	private Transform _bossTargetTransform; //Field offset: 0x68
	[SerializeField]
	private float _fireRate; //Field offset: 0x70
	[SerializeField]
	private GameObject _enemyCreationZones1; //Field offset: 0x78
	[SerializeField]
	private GameObject _enemyCreationZones2; //Field offset: 0x80
	[SerializeField]
	private AudioSource _startBossAttackSound; //Field offset: 0x88
	[SerializeField]
	private BackgroundAudioSwitcher _backgroundAudioSwitcher; //Field offset: 0x90
	[SerializeField]
	private int _resourceCountToInvoke; //Field offset: 0x98
	[SerializeField]
	private List<Behaviour> _objectsToActivate; //Field offset: 0xA0
	[CompilerGenerated]
	private int <下丌三丄一丆丝丑专>k__BackingField; //Field offset: 0xA8
	public List<CampaignBuildArea> BuildAreas; //Field offset: 0xB0
	private StringBuilder 丕且丑丒万丞丂丞丘; //Field offset: 0xB8
	private KeyValuePair<int, string> 与三丆丛丒丛与丁丞; //Field offset: 0xC0
	private float 丂丛与丘丈丘上丛丑; //Field offset: 0xD0
	private int 一东丌丈万丄丏丑丘; //Field offset: 0xD4
	private Coroutine 万丟丑业丛丄上丂丗; //Field offset: 0xD8
	private bool 东丗丙丕丟专专七七; //Field offset: 0xE0

	private InGameGUIPart_Campaign_debug_campaign5 丆丏与且丙三下业不
	{
		 get { } //Length: 95
	}

	public int 三上专丁三丙丂东丂
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public CampaignBuildController() { }

	public void DestroyNotification(string 世业东丏三七丂丂丈) { }

	[CompilerGenerated]
	public int get_PlayerResourceCount() { }

	public int GetShieldCount() { }

	public int GetUncompletedTurretCount() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	public void OnPickup() { }

	public void SetResourceCount(int 丗不专世丝与丂丆与) { }

	[IteratorStateMachine(typeof(丛万七丒丗与不丝丒))]
	private IEnumerator Start() { }

	private void Update() { }

	public void UpdateHeathView(与丘丕丂丙不丒丆上 三丂专丝万丘丌上丛, float 下丝七丗业丁丒三一) { }

	private void 一丘东三下一丆丆丒(与丘丕丂丙不丒丆上 三丂专丝万丘丌上丛, int 丆三丐专丅丟丅丙一) { }

	private string 丁东七丂丛丆且丐丘(int 且丝丂丄丄万且下丕) { }

	private void 七丂丅万丟丙一三一(CampaignBase 专七丟专丆东丙丅丟) { }

	[CompilerGenerated]
	private void 上丌三丞万丘丙不丗(int 丁丗世下七丒丑丏丒) { }

	private void 丌丂不丞丝丂丟世一() { }

	private void 丌丝丈丒丏世丏丝与() { }

	[CompilerGenerated]
	private BuildingUI 丒与丏丒三丞一东专(int 不丟丏丑丆丄丝丛丑, 与丘丕丂丙不丒丆上 下丄丒与丘一专丘丙) { }

	[CompilerGenerated]
	private void 丒丘丒一下丙不丑不() { }

	private InGameGUIPart_Campaign_debug_campaign5 世丒丅且三丞一专万() { }

	[CompilerGenerated]
	private bool 丙丆业一丏丝丄下下() { }

	private void 东丅丂丆与丏业丅丒(string 丈丟丐与三丕丈万七) { }

	[IteratorStateMachine(typeof(丆丒一丏丘丛丕丙专))]
	private IEnumerator 东不丛东七丐丙三丑() { }

	private void 丞万三丈丙丂丕丌丂(int 丅与丐丄七丏丏东丗) { }

}
