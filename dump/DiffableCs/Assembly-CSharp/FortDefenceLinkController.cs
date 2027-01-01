//Type is in global namespace

internal sealed class FortDefenceLinkController : PGBehaviour
{
	[CompilerGenerated]
	private sealed class 不丟丁丗丞七丄丞丛 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public FortDefenceLinkController <>4__this; //Field offset: 0x20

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
		public 不丟丁丗丞七丄丞丛(int <>1__state) { }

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

	internal static FortDefenceLinkController 丆丐丗丘与丒丟丛万; //Field offset: 0x0
	public DamageableObject damageDoor; //Field offset: 0x50
	public DamageableObject damageChest; //Field offset: 0x58
	[SerializeField]
	private List<DamageableObject> _listTargets; //Field offset: 0x60
	[SerializeField]
	private List<TargetSettigsType> _listTargetSettings; //Field offset: 0x68
	public List<SettingsSpawnMobWave> listPointSpawn; //Field offset: 0x70
	public float timeForShowNextWaveLable; //Field offset: 0x78
	public float damageBotFromTurretsCoeff; //Field offset: 0x7C
	public FortDamageableGenerator baseGenerator; //Field offset: 0x80
	[SerializeField]
	private List<FortPortalForPlayerController> _listTeleports; //Field offset: 0x88
	public AltarePoint point; //Field offset: 0x90
	private int 丒丐丑万丝丗七丕丑; //Field offset: 0x98
	public DamageableObjectTopRoundInfo damageableTopRoundInfo; //Field offset: 0xA0
	public WaveTopRoundInfo waveTopRoundInfo; //Field offset: 0xA8
	public ScoreTopRoundInfo scoreTopRoundInfo; //Field offset: 0xB0
	public PlaceTopRoundInfo placeTopRoundInfo; //Field offset: 0xB8
	public string icon_chest; //Field offset: 0xC0
	public string icon_door; //Field offset: 0xC8
	public string key_chest; //Field offset: 0xD0
	public string key_doors; //Field offset: 0xD8
	public string key_Start_Wave; //Field offset: 0xE0
	public string key_Start_Game; //Field offset: 0xE8
	public string key_Start_Next_Wave; //Field offset: 0xF0
	private List<float> 业丒丝丗丘丘丏丏丐; //Field offset: 0xF8
	private List<HitBox> 七丟东丂丆丌丘七丒; //Field offset: 0x100
	[SerializeField]
	private List<BonuseWithWeight> _listBonuseWithWeight; //Field offset: 0x108
	internal Dictionary<三专与不丞东且丑丒, float> 丑三丈丑丌丒丆万东; //Field offset: 0x110
	public float lifeTimeBonuse; //Field offset: 0x118
	public float percentSpawnBonuse; //Field offset: 0x11C

	public FortDefenceLinkController() { }

	private void Awake() { }

	public FortPortalForPlayerController GetTeleport() { }

	[IteratorStateMachine(typeof(不丟丁丗丞七丄丞丛))]
	private IEnumerator Start() { }

	private void Update() { }

	internal List<三丁丏丙丙三丄七丘> 万丏世下万丙东与业(丝丐世业丄丒丞一丏 丌丙三丌上丌丝专不) { }

	internal 丙丁丒丆万丕丝丕丞 丗丛业上丅东丞丒一() { }

	internal HitBox 丕丑且丏上丁上下一() { }

	private void 世世业与丟丛丅丌丆() { }

	internal void 丟不世丈丑丁丂七三(DamageableObject 且丏且丕专一丗丏丝) { }

}
