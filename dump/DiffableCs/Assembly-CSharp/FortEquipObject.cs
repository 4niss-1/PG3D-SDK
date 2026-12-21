//Type is in global namespace

public class FortEquipObject : PGBehaviour
{
	[CompilerGenerated]
	private sealed class 丁专丕丂丘丁一丛与 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public FortEquipObject <>4__this; //Field offset: 0x20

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
		public 丁专丕丂丘丁一丛与(int <>1__state) { }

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

	protected const float 且下丙丑七丕丈丐丗; //Field offset: 0x0
	private bool 丑万上下七丌丏丟世; //Field offset: 0x50
	internal 丅丐丏世一一丛业东 东丄一丛上与丝丗丙; //Field offset: 0x58
	internal int 丄丑丗丗七上七丗业; //Field offset: 0x60
	[HideInInspector]
	public byte fortObjectID; //Field offset: 0x64
	protected string 丏丆丌丏丈丙且丗丗; //Field offset: 0x68
	internal string 上丅丗丄业丞万丟世; //Field offset: 0x70
	[Header("Offline mode")]
	public bool offlineMode; //Field offset: 0x78
	public Transform offlineTarget; //Field offset: 0x80
	public float offlineDamage; //Field offset: 0x88
	public float offlineMaxHealthFortObject; //Field offset: 0x8C
	[CompilerGenerated]
	private Action<Single> 丅丗丐一世丅丛三丕; //Field offset: 0x90
	[Space(15)]
	public float health; //Field offset: 0x98
	protected float 专丝丈三丟世丁丝丄; //Field offset: 0x9C
	[HideInInspector]
	public double respawnTimer; //Field offset: 0xA0
	protected Transform 丗丛与丝丂丟业上丗; //Field offset: 0xA8
	internal PlayerDamageable 且万七丁与丁丈不丁; //Field offset: 0xB0
	[SerializeField]
	private List<BotChangeDamageMaterial> _listBotChangerMaterials; //Field offset: 0xB8
	internal BaseEquipmentController 世上业下专丙丑下丁; //Field offset: 0xC0
	internal bool 丑丈丗丟下三丅丙专; //Field offset: 0xC8
	private ObjectOnDamagePoisonParams 丙丂与丞丝三专丄一; //Field offset: 0xD0

	public event Action<Single> 丅丗丐一世丅丛三丕
	{
		[CompilerGenerated]
		 add { } //Length: 186
		[CompilerGenerated]
		 remove { } //Length: 186
	}

	internal string 丈七丕世丈丄丑丘一
	{
		internal get { } //Length: 5
	}

	internal ObjectOnDamagePoisonParams 丏丗东丞丌丅与三丟
	{
		internal get { } //Length: 173
	}

	internal float 丑七专丐七丙丕丕世
	{
		internal get { } //Length: 469
	}

	internal float 丒丗丐丁丝丛丁丁丝
	{
		internal get { } //Length: 39
	}

	public bool 世丙丑丆丅丌万丟下
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	internal float 丙丑且丄丈一丛丙丏
	{
		internal get { } //Length: 168
	}

	internal float 丟丄丒万专丙且丄丙
	{
		internal get { } //Length: 406
	}

	public FortEquipObject() { }

	public override void Activate() { }

	[CompilerGenerated]
	public void add_OnDamageApplied(Action<Single> 丒丂丐丘丂三丅丐丕) { }

	public override void AttackTargetRPC(bool 丁东丛丘丁丈丟丕一 = false) { }

	public override void AttackTargetsRPC(double 下丂万丑世丛丆七丝) { }

	public override void AttackTargetsRPC(Int32[] 七业丏丅丁下丐万世, Byte[] 丁丒丛且丞下丑丅丂) { }

	public override void Deactivate() { }

	public bool get_isActive() { }

	[CompilerGenerated]
	public void remove_OnDamageApplied(Action<Single> 丒丂丐丘丂三丅丐丕) { }

	public void RemoveTargetRPC(int 丑丂丁七不丛丙丙丑, byte 专丕丏业丆不七丌丒) { }

	public void set_isActive(bool 丒丂丐丘丂三丅丐丕) { }

	public override void SetDestinationRPC(Vector3 不丌万丙世丁丞丁丄, float 丘丝下上七与丈丝七) { }

	public void SetTargetRPC(int 丑丂丁七不丛丙丙丑, byte 专丕丏业丆不七丌丒) { }

	public override void ShotArtillery(Vector2[] 丗专丁丙丛丙丝丗丂) { }

	public override void ShotArtillery(Vector2[] 丗专丁丙丛丙丝丗丂, float 丆丒七丈丅东且丛业) { }

	public override void SyncronizeRPC(float 丙丕三丑丐世丕丁上, double 丘丑万丐丝丞丘下丏) { }

	protected void 丁丄丘丅业业丏三上() { }

	internal float 丄丙万业丐丏世丕丁() { }

	internal PhotonView 丅一专不丘丝丐丛丕(专东与丐丛丈丌丏丙 丈丑丙业上丘丗七万) { }

	internal 丆丂丏三丆丅不丂丛 丆与丒不丟丆丗丌专(专东与丐丛丈丌丏丙 丈丑丙业上丘丗七万) { }

	internal void 三与一丄丅且上世丒(Transform 丞丈丗下上丕丈七丕) { }

	internal string 上上下下丆丘丞三丘() { }

	internal float 丐丂丁不丛七丗丒丈() { }

	internal void 丑丅丌丝专丄下丁丁(float 下七丟业专专丆丄丝) { }

	[IteratorStateMachine(typeof(丁专丕丂丘丁一丛与))]
	private IEnumerator 丑与不三丛丙丁丈丆() { }

	protected Transform 丑专一丕世丟万下下(int 丑丂丁七不丛丙丙丑, byte 专丕丏业丆不七丌丒) { }

	internal ObjectOnDamagePoisonParams 丒且丏丁一丒丕丙丟() { }

	internal override void 丒丙丝上世丟丙丏丑(byte 丅丐丝与一丌丛丑丒, BaseEquipmentController 丕丌七丞下丙丞丅丐) { }

	internal void 专丑丑丞丗丑七丈丐(float 丝丑丑业不丞丑丌三, int 丞丛世世丏丗丙上不 = 0, 丟下丆三丈三丞丆三 丁丏丒业丘丈丛世丛 = 0) { }

	internal float 专丘三不丒丗丈丗丏() { }

	internal float 且丝丁丏三丈丒东丑() { }

	internal bool 丛专丗丟三东万丗丈(专东与丐丛丈丌丏丙 丈丑丙业上丘丗七万) { }

	internal override void 丞丞丈专东丈丝丕上(float 丟丄丒万专丙且丄丙, int 丞丛世世丏丗丙上不 = 0, 丟下丆三丈三丞丆三 丁丏丒业丘丈丛世丛 = 0) { }

	internal void 丞丟且丝丆丕丟丟东(float 丅丆七世不丝丁丝丂) { }

}
