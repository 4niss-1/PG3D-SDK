//Type is in global namespace

internal class DamageableObject : MonoBehaviour, 专东与丐丛丈丌丏丙, 丂丘东丈三丏专丈专
{
	[CompilerGenerated]
	private sealed class 丙一丏丝与一东丂东 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public DamageableObject <>4__this; //Field offset: 0x20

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
		public 丙一丏丝与一东丂东(int <>1__state) { }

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
	private Action<DamageableObject> 丘丐丛且世丁东丞下; //Field offset: 0x20
	[CompilerGenerated]
	private Action<DamageableObject> 七丟下与丝三丕丒七; //Field offset: 0x28
	[CompilerGenerated]
	private Action 丗丞丅丐丈丞东丌丝; //Field offset: 0x30
	[CompilerGenerated]
	private Action 丙且丑且丅丒丟七丙; //Field offset: 0x38
	[CompilerGenerated]
	private Action 丘丛丒丐丈世丈丐丙; //Field offset: 0x40
	[SerializeField]
	private DamageableObjectResist _resist; //Field offset: 0x48
	public bool isEnemyToMe; //Field offset: 0x50
	[SerializeField]
	private float _health; //Field offset: 0x54
	public bool isImmortal; //Field offset: 0x58
	public bool disableOnKill; //Field offset: 0x59
	[CompilerGenerated]
	private float <丂不丌三丒丌丒丟三>k__BackingField; //Field offset: 0x5C
	private float 丌丄丄丏丏丈下丏丕; //Field offset: 0x60
	private bool 丕丗一丐万丙丞下丁; //Field offset: 0x64
	[SerializeField]
	private PhotonView _photonView; //Field offset: 0x68
	[SerializeField]
	private BotChangeDamageMaterial _botChangerMaterial; //Field offset: 0x70
	[SerializeField]
	private List<BotChangeDamageMaterial> _listBotChangerMaterials; //Field offset: 0x78
	[SerializeField]
	private bool _useMultipler; //Field offset: 0x80
	[CompilerGenerated]
	private int <丂丏丏丙丆丐丌丐丗>k__BackingField; //Field offset: 0x84

	internal event Action<DamageableObject> 七丟下与丝三丕丒七
	{
		[CompilerGenerated]
		internal add { } //Length: 172
		[CompilerGenerated]
		internal remove { } //Length: 172
	}

	internal event Action 丗丞丅丐丈丞东丌丝
	{
		[CompilerGenerated]
		internal add { } //Length: 158
		[CompilerGenerated]
		internal remove { } //Length: 158
	}

	internal event Action<DamageableObject> 丘丐丛且世丁东丞下
	{
		[CompilerGenerated]
		internal add { } //Length: 172
		[CompilerGenerated]
		internal remove { } //Length: 172
	}

	internal event Action 丘丛丒丐丈世丈丐丙
	{
		[CompilerGenerated]
		internal add { } //Length: 158
		[CompilerGenerated]
		internal remove { } //Length: 158
	}

	internal event Action 丙且丑且丅丒丟七丙
	{
		[CompilerGenerated]
		internal add { } //Length: 158
		[CompilerGenerated]
		internal remove { } //Length: 158
	}

	public private float 丆三丁丟丁丕丕丕丏
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public override int 上丏丒三且丐丕丄三
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public override Transform 丌丁丘丁与丞丅上三
	{
		 get { } //Length: 35
	}

	internal float 与世七丌一丆丅丂丛
	{
		internal get { } //Length: 6
	}

	public override bool 丙七丛丁丕丙丙世不
	{
		 get { } //Length: 3
	}

	public override float 业丘七业专丝东丕丏
	{
		 get { } //Length: 6
	}

	public DamageableObject() { }

	public override void ApplyDamage(float 丟丄丒万专丙且丄丙, 专东与丐丛丈丌丏丙 丕丂丆丝七专丝丑丅, Collider 业丝上丏万丂丙丒上, Vector3 丅丝丒且东一丐丟丐, 丟下丆三丈三丞丆三 丁丏丒业丘丈丛世丛, 世丆业三下丟一丙丈 丙丒丕丕丙丝丅丗丛 = 0, string 丕丘专丝万丟丂丐丟 = "", int 丙丌丛万丏世丄与丁 = 0, 丂万丐丐上丒一丌丈 丐万丁丕丌下丂丗丁 = null) { }

	private void Awake() { }

	public override bool get_isLivingTarget() { }

	[CompilerGenerated]
	public float get_LastDamage() { }

	public override float get_maxHealth() { }

	[CompilerGenerated]
	public override int get_moduleResistShownFrame() { }

	public override Transform get_transform() { }

	public void GetDamageRPC(float 不七业丕丆上丆丕下, int 与一业丞丂且丆丘丌) { }

	public override bool IsDead() { }

	public override bool IsEnemyTo(Player_move_c 且丈丂下万专丆丅丅) { }

	private void OnDestroy() { }

	public override bool OnEventFired(byte 丄三东丂丘丅丅丄一, Object[] 丗丐一丕丏丌丕且丐) { }

	private void OnPhotonPlayerConnected(万不丝丐丝丘丈且丌 且丈丂下万专丆丅丅) { }

	[CompilerGenerated]
	public override void set_moduleResistShownFrame(int 丒丂丐丘丂三丅丐丕) { }

	private void Start() { }

	[CompilerGenerated]
	internal void 丄丁东丞丌丛丐丘丑(Action 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	internal void 丄东丏丞且万三丅一(Action 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	internal void 万丑不丑丄丈丛下丙(Action<DamageableObject> 丒丂丐丘丂三丅丐丕) { }

	internal float 丈三上业下且丅上丗() { }

	[CompilerGenerated]
	internal void 丈上丘一下丒丙丗世(Action 丒丂丐丘丂三丅丐丕) { }

	private void 上万丑丈丏丌丙不丐(bool 丈丏一丒丑丈丄东丗) { }

	[CompilerGenerated]
	internal void 下丙丆业丞不丒丙丁(Action<DamageableObject> 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	private void 丏丂丘七丆丄不七丝(float 丒丂丐丘丂三丅丐丕) { }

	[IteratorStateMachine(typeof(丙一丏丝与一东丂东))]
	private IEnumerator 丑与不三丛丙丁丈丆() { }

	internal void 丒丏丕下世丝丆专丌() { }

	[CompilerGenerated]
	internal void 丒丒下与东丞七丙不(Action 丒丂丐丘丂三丅丐丕) { }

	private void 专丑丑丞丗丑七丈丐(float 不七业丕丆上丆丕下) { }

	private void 丗丝丁丟丟丗丁丂丞() { }

	[CompilerGenerated]
	internal void 且丅上丄业业丗不丛(Action 丒丂丐丘丂三丅丐丕) { }

	internal void 且上丅丅与不丏下东(float 丁丝专东丗一丈七三) { }

	internal void 世丒丂丂丌不且七丝(BotChangeDamageMaterial 丞丟丟东一三丐专三, List<BotChangeDamageMaterial> 专七丂丄丂七丒丐丘) { }

	internal void 世丙丁三丁一丕丝丛(float 丁丝专东丗一丈七三) { }

	[CompilerGenerated]
	internal void 丛丒丂丁丐丗专丕丟(Action 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	internal void 东丅丆与且丙下七七(Action<DamageableObject> 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	internal void 丝丙丕丑丞世万丄与(Action<DamageableObject> 丒丂丐丘丂三丅丐丕) { }

	internal void 丟丂东丒万万下丛丘(PhotonView 丙一丝丑下丑丞丈与) { }

}
