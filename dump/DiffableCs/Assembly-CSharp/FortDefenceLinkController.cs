//Type is in global namespace

internal sealed class FortDefenceLinkController : PGBehaviour
{
	[CompilerGenerated]
	private sealed class 丛业丌丏且丟丌丂丕 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public FortDefenceLinkController <>4__this; //Field offset: 0x20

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
		public 丛业丌丏且丟丌丂丕(int <>1__state) { }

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

	internal static FortDefenceLinkController 三丄丌丛丏丅与丗丏; //Field offset: 0x0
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
	private int 丄三东丂丘丅丅丄一; //Field offset: 0x98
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
	private List<Single> 丝丒丝丂丕丒丞丕丄; //Field offset: 0xF8
	private List<HitBox> 三丛丕七丌下下上丒; //Field offset: 0x100
	[SerializeField]
	private List<BonuseWithWeight> _listBonuseWithWeight; //Field offset: 0x108
	internal Dictionary<丆一专丅丏一丂丞丒, Single> 丏上丆丒下丐世七丈; //Field offset: 0x110
	public float lifeTimeBonuse; //Field offset: 0x118
	public float percentSpawnBonuse; //Field offset: 0x11C

	public FortDefenceLinkController() { }

	private void Awake() { }

	public FortPortalForPlayerController GetTeleport() { }

	[IteratorStateMachine(typeof(丛业丌丏且丟丌丂丕))]
	private IEnumerator Start() { }

	private void Update() { }

	internal HitBox 一三三丗丗上丄上万() { }

	internal 专东与丐丛丈丌丏丙 不丘丈专丆世丑丆丏() { }

	private void 丗万丅专丟东丑丗世() { }

	internal List<专丌一丅业上丘七七> 丗三丘丙丗专丏东丅(丄丂下丈丒丟丟丒且 与七丕丗丙丕三丌丆) { }

	internal void 业丂东丂丐丘丘七丐(DamageableObject 三业丂三三与丛丐丑) { }

}
