//Type is in global namespace

public class CampaignBuildController : PGBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<CampaignBuildArea, Boolean> <>9__24_1; //Field offset: 0x8
		public static Action <>9__27_0; //Field offset: 0x10
		public static Func<CampaignBuildArea, Boolean> <>9__31_0; //Field offset: 0x18
		public static Func<CampaignBuildArea, Boolean> <>9__32_0; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		internal void 丅七一丆丕丅世丒丈() { }

		internal bool 丘丑丆丛丄与丒丂丈(CampaignBuildArea x) { }

		internal bool 丛丂上丁丌下与丛且(CampaignBuildArea x) { }

		internal bool 东丗丐万丄丅三上东(CampaignBuildArea x) { }

	}

	[CompilerGenerated]
	private sealed class 丈三不丌丂不不丛不
	{
		public CampaignBuildArea buildArea; //Field offset: 0x10
		public BuildingUI label; //Field offset: 0x18

		public 丈三不丌丂不不丛不() { }

		internal void 丆丗丁丐七丂丒丗七(string text) { }

	}

	[CompilerGenerated]
	private sealed class 三一七丒三专丞丑丂 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public CampaignBuildController <>4__this; //Field offset: 0x20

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
		public 三一七丒三专丞丑丂(int <>1__state) { }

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
	private sealed class 丌七七专世丈下丁上 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public CampaignBuildController <>4__this; //Field offset: 0x20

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
		public 丌七七专世丈下丁上(int <>1__state) { }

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

	private const string 丟业不丟丅丆丌不丒; //Field offset: 0x0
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
	private int <丘世下丙丄丅且世专>k__BackingField; //Field offset: 0xA8
	public List<CampaignBuildArea> BuildAreas; //Field offset: 0xB0
	private StringBuilder 丑丛丁丗丑丄丑丙丗; //Field offset: 0xB8
	private KeyValuePair<Int32, String> 丘东与世丏丌丂丞丄; //Field offset: 0xC0
	private float 不不一丁东三不丁东; //Field offset: 0xD0
	private int 丘丄丐丙丒丞三三东; //Field offset: 0xD4
	private Coroutine 丁丌与世丗丄丝上丝; //Field offset: 0xD8
	private bool 与且丁世丗丕万丌一; //Field offset: 0xE0

	public private int 丌七业世丏丁丅丙不
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	private InGameGUIPart_Campaign_debug_campaign5 不与丈丏丐业丞万丅
	{
		private get { } //Length: 95
	}

	public CampaignBuildController() { }

	public void DestroyNotification(string 与丏丂万一丌不万丂) { }

	[CompilerGenerated]
	public int get_PlayerResourceCount() { }

	public int GetShieldCount() { }

	public int GetUncompletedTurretCount() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	public void OnPickup() { }

	public void SetResourceCount(int 丅万丟万丙丅三丝东) { }

	[IteratorStateMachine(typeof(三一七丒三专丞丑丂))]
	private IEnumerator Start() { }

	private void Update() { }

	public void UpdateHeathView(丄丄丅丑专丕万丂一 丈与丄丂业丅丞不一, float 丟丄丒万专丙且丄丙) { }

	private void 七丅丆丙丙下丐丈与(CampaignBase 丝且丈丐世丏上丈东) { }

	private InGameGUIPart_Campaign_debug_campaign5 七与与三上丝丅丕丅() { }

	private void 丅丘与丆丝丞丌丄丛() { }

	[CompilerGenerated]
	private void 不丒丗丄上丌东东一() { }

	private void 与丒丌丝丌丒一丆丑(string 一且丂业丕万且丆与) { }

	[CompilerGenerated]
	private void 且丏丑与丒丄丐上上(int 丒丂丐丘丂三丅丐丕) { }

	private void 世丙丁三丁一丕丝丛(丄丄丅丑专丕万丂一 丈与丄丂业丅丞不一, int 业丘七业专丝东丕丏) { }

	private void 世丙丂丆丕丙丕且丑() { }

	[CompilerGenerated]
	private bool 丘世丕丄丄丑丙丅丛() { }

	[CompilerGenerated]
	private BuildingUI 丘丝丛七丆丙一丂且(int 丅丐丝与一丌丛丑丒, 丄丄丅丑专丕万丂一 丕七上七丅业丕与丛) { }

	[IteratorStateMachine(typeof(丌七七专世丈下丁上))]
	private IEnumerator 丙专丏丐世丟世不业() { }

	private void 业丌丕丒丙与丈专丏(int 丙丗一专下丐丘丅万) { }

	private string 丟丆上且东丞丙不下(int 丆丐丒丝丕丂不丟一) { }

}
