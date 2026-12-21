//Type is in global namespace

internal class ChestBatleRoyale : MonoBehaviour, 专东与丐丛丈丌丏丙
{
	internal enum 丆丛东丅东丆丂丙丂 : int
	{
		Small = 0,
		Big = 1,
		Royale = 2,
		AirDrop = 3,
		Gadget = 4,
	}

	[CompilerGenerated]
	private sealed class 三丈东丌丆世万丄丗 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public ChestBatleRoyale <>4__this; //Field offset: 0x20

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
		public 三丈东丌丆世万丄丗(int <>1__state) { }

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
	private sealed class 丌下业丟丗丕丅三丑 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public ChestBatleRoyale <>4__this; //Field offset: 0x20
		private float <timer>5__2; //Field offset: 0x28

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
		public 丌下业丟丗丕丅三丑(int <>1__state) { }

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

	internal enum 丏丄丘丁上丌东业丂 : int
	{
		None = 0,
		Weapon = 1,
		Gadget = 2,
		Consumable = 3,
		Portalium = 4,
	}

	internal enum 丝丙丘丈不丏丈三丑 : int
	{
		Off = 0,
		Chest = 1,
		End = 2,
	}

	public 丆丛东丅东丆丂丙丂 typeChest; //Field offset: 0x20
	private 丅丅丅且丅业与丟丂 世丟丞丝三丝丗丁丆; //Field offset: 0x28
	public float sqrDistanceMin; //Field offset: 0x30
	public short index; //Field offset: 0x34
	public AudioClip brokenAudio; //Field offset: 0x38
	public Transform chest; //Field offset: 0x40
	private Vector3 丏七世不丝丝丗丐丐; //Field offset: 0x48
	public GameObject chestSmoke; //Field offset: 0x58
	[HideInInspector]
	public 丝丙丘丈不丏丈三丑 state; //Field offset: 0x60
	private bool 丁丑丛丄丗不世丆不; //Field offset: 0x64
	public bool isBonusUsed; //Field offset: 0x65
	private Coroutine 不丑丐丐丟万世东丒; //Field offset: 0x68
	[CompilerGenerated]
	private Transform <与丞上丒丂下万丄三>k__BackingField; //Field offset: 0x70
	private Animation 丛丁丐下且与下丄丟; //Field offset: 0x78
	private bool 上丏丑丈丒丌丅丁下; //Field offset: 0x80
	private 丑丞业丌丕丝丁三下 万与与丘且丈丟丙丕; //Field offset: 0x88
	private AudioSource 丅且丁一丗下丟丈丏; //Field offset: 0x90
	private SkinnedMeshRenderer 一一三丑一一丘丙东; //Field offset: 0x98
	[SerializeField]
	private GameObject royaleChest; //Field offset: 0xA0
	[SerializeField]
	private GameObject royaleChestLow; //Field offset: 0xA8
	[SerializeField]
	private GameObject marker; //Field offset: 0xB0
	private Coroutine 且丒丗一下上丐万万; //Field offset: 0xB8
	private float 一上丝且上丛专丅丁; //Field offset: 0xC0
	public float progressLockMineBonus; //Field offset: 0xC4
	private float 丝丗万一不丆东三丘; //Field offset: 0xC8
	private float 丈丞丗丐万丆下专七; //Field offset: 0xCC
	private float 丙下丕丌丘专丟丆上; //Field offset: 0xD0
	private bool 丙丌不丟丌丁三丙丙; //Field offset: 0xD4
	private float 丑丗世东丐丞世下业; //Field offset: 0xD8
	private bool 上丙下东七万丗三三; //Field offset: 0xDC
	[CompilerGenerated]
	private int <丂丏丏丙丆丐丌丐丗>k__BackingField; //Field offset: 0xE0

	public override int 上丏丒三且丐丕丄三
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public bool 丌丂东丐丟东业一丘
	{
		 get { } //Length: 17
		 set { } //Length: 4
	}

	internal Transform 不丘丘丏东丂东丅世
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public override bool 丙七丛丁丕丙丙世不
	{
		 get { } //Length: 3
	}

	public override float 业丘七业专丝东丕丏
	{
		 get { } //Length: 9
	}

	public ChestBatleRoyale() { }

	public override void ApplyDamage(float 丟丄丒万专丙且丄丙, 专东与丐丛丈丌丏丙 丕丂丆丝七专丝丑丅, Collider 业丝上丏万丂丙丒上, Vector3 丅丝丒且东一丐丟丐, 丟下丆三丈三丞丆三 丁丏丒业丘丈丛世丛, 世丆业三下丟一丙丈 丙丒丕丕丙丝丅丗丛 = 0, string 丕丘专丝万丟丂丐丟 = "", int 丙丌丛万丏世丄与丁 = 0, 丂万丐丐上丒一丌丈 丐万丁丕丌下丂丗丁 = null) { }

	private void Awake() { }

	public bool get_IsActiveChest() { }

	public override bool get_isLivingTarget() { }

	public override float get_maxHealth() { }

	[CompilerGenerated]
	public override int get_moduleResistShownFrame() { }

	public float GetGamePlayForBaseGamePlay(int 丕世世丄下一丂且丝, int 丑且丑丛丗丐丛丘丂) { }

	public void HideForce() { }

	public override bool IsDead() { }

	public override bool IsEnemyTo(Player_move_c 且丈丂下万专丆丅丅) { }

	private void OnDestroy() { }

	private void OnDrawGizmos() { }

	public void set_IsActiveChest(bool 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	public override void set_moduleResistShownFrame(int 丒丂丐丘丂三丅丐丕) { }

	public void SetBonusState() { }

	public void UpdateChest(bool 丟不丛丅三不丆丌丄, bool 丝丏世丒丝东不丅世, float 上业丝丐丘丘丏且丘, bool 丅万丐丁丟上丅且一, Vector3 业丝业丈三且七丞世, bool 丏下丅丕万七上丐丕) { }

	[IteratorStateMachine(typeof(三丈东丌丆世万丄丗))]
	private IEnumerator 丁三专丁丝与丁不上() { }

	internal 丏下与丌东丘丑且丅 丅丌不丆丏丏丑专丕(int 不三一丐七一丁丅丒) { }

	internal void 丅与上三丅七丑丘丝(byte 业丑丞世丝丟丞丂丕) { }

	internal void 丆丑丙不下丝丌丞丕(bool 且丁三不丈专丒专丏) { }

	[CompilerGenerated]
	private void 三丆业且世下一丐丆(Transform 丒丂丐丘丂三丅丐丕) { }

	[IteratorStateMachine(typeof(丌下业丟丗丕丅三丑))]
	private IEnumerator 下丑丒丁丄丟万丐丄() { }

	private override Transform 丌一丑丗丒丄丄丌丁() { }

	[CompilerGenerated]
	internal Transform 专上一丁丆一世丑丈() { }

	internal void 丞上丕下丏丁万三丛(丅丅丅且丅业与丟丂 世丟丞丝三丝丗丁丆) { }

	internal int 丞丒丑丗丏且丗一丅() { }

	internal byte 丞且业丌与世丝丞丒() { }

}
