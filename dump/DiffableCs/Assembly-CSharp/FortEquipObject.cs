//Type is in global namespace

public class FortEquipObject : PGBehaviour
{
	[CompilerGenerated]
	private sealed class 丆丆丁不东专七下下 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public FortEquipObject <>4__this; //Field offset: 0x20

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
		public 丆丆丁不东专七下下(int <>1__state) { }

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

	protected const float 丄丑业丆不丘一丑丑; //Field offset: 0x0
	private bool 丁专且丏丁丄一丙丕; //Field offset: 0x50
	internal 丛丅丘三丑丙丗丆丒 丈丑丛且丌丄上东丄; //Field offset: 0x58
	internal int 丅丁丌丅丅不丞丞七; //Field offset: 0x60
	[HideInInspector]
	public byte fortObjectID; //Field offset: 0x64
	protected string 丅上且丒且丘一丂丘; //Field offset: 0x68
	internal string 丗丑丘丝一丐一丑丑; //Field offset: 0x70
	[Header("Offline mode")]
	public bool offlineMode; //Field offset: 0x78
	public Transform offlineTarget; //Field offset: 0x80
	public float offlineDamage; //Field offset: 0x88
	public float offlineMaxHealthFortObject; //Field offset: 0x8C
	[CompilerGenerated]
	private Action<float> 丄业丏丁丌且业下丞; //Field offset: 0x90
	[Space(15)]
	public float health; //Field offset: 0x98
	protected float 七丄丒与丗丕丛丈丛; //Field offset: 0x9C
	[HideInInspector]
	public double respawnTimer; //Field offset: 0xA0
	protected Transform 世丐不世不东万丘丈; //Field offset: 0xA8
	internal PlayerDamageable 下丌一七丘丙丐丕丕; //Field offset: 0xB0
	[SerializeField]
	private List<BotChangeDamageMaterial> _listBotChangerMaterials; //Field offset: 0xB8
	internal BaseEquipmentController 丘丛丙且丕不丌丁与; //Field offset: 0xC0
	internal bool 丟专万不丟七丙丑丙; //Field offset: 0xC8
	private ObjectOnDamagePoisonParams 丌丌万丘丟丛丑东与; //Field offset: 0xD0

	public event Action<float> 丄业丏丁丌且业下丞
	{
		[CompilerGenerated]
		 add { } //Length: 186
		[CompilerGenerated]
		 remove { } //Length: 186
	}

	internal string 七丕七下丒丂且丆万
	{
		 get { } //Length: 5
	}

	internal float 三七且丁万七业世上
	{
		 get { } //Length: 39
	}

	internal float 下丝七丗业丁丒三一
	{
		 get { } //Length: 406
	}

	internal ObjectOnDamagePoisonParams 丐丙丛三丄一丄丆一
	{
		 get { } //Length: 173
	}

	public bool 丗丗七丕万丗丄丞丂
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	internal float 丗丟丝丞丒三与上不
	{
		 get { } //Length: 469
	}

	internal float 丟丞丅且丏上丄丝一
	{
		 get { } //Length: 168
	}

	public FortEquipObject() { }

	public virtual void Activate() { }

	[CompilerGenerated]
	public void add_OnDamageApplied(Action<float> 丁丗世下七丒丑丏丒) { }

	public virtual void AttackTargetRPC(bool 业丆三上丑丕七七丝 = false) { }

	public virtual void AttackTargetsRPC(double 丑丒不三上丕丛下万) { }

	public virtual void AttackTargetsRPC(int[] 丑丂下世业丄丕丕且, byte[] 世一丂丙丛业不七不) { }

	public virtual void Deactivate() { }

	public bool get_isActive() { }

	[CompilerGenerated]
	public void remove_OnDamageApplied(Action<float> 丁丗世下七丒丑丏丒) { }

	public void RemoveTargetRPC(int 丌丟丒一丑丛丝丒丗, byte 丈万不不一东丑专丐) { }

	public void set_isActive(bool 丁丗世下七丒丑丏丒) { }

	public virtual void SetDestinationRPC(Vector3 丒下丅丞丛不丝业上, float 丒与丟七不丁丌上丞) { }

	public void SetTargetRPC(int 丌丟丒一丑丛丝丒丗, byte 丈万不不一东丑专丐) { }

	public virtual void ShotArtillery(Vector2[] 世丆丟三与丝上丒丄) { }

	public virtual void ShotArtillery(Vector2[] 世丆丟三与丝上丒丄, float 丝丌丟丂丑丑与丆丐) { }

	public virtual void SyncronizeRPC(float 丌一丟丌丁与丆丟丗, double 业七专与丂专世万丅) { }

	internal void 丁与东七丒丑丅丙且(Transform 上丅不丆不丌丏丘丏) { }

	internal bool 丂与丆丞丙不下丄丌(丙丁丒丆万丕丝丕丞 世一丆世丑丁丝丘丑) { }

	internal float 七丕丅东丅丛丅万丙() { }

	protected void 丆丆丌七一上丆世丈() { }

	[IteratorStateMachine(typeof(丆丆丁不东专七下下))]
	private IEnumerator 丆丈丝丐上丙世丄丑() { }

	internal void 丈一丑丏世丟专丑一(float 丛丁丈丗丘不丝丂丕, int 丌下丑下丆丑且丙万 = 0, 七丙丗专丂丆丙专丗 丅专丂丒专丟丄丄业 = 0) { }

	internal float 丈丗下且丘一丏丌丕() { }

	internal virtual void 三丝万丂下世丕丒丁(float 下丝七丗业丁丒三一, int 丌下丑下丆丑且丙万 = 0, 七丙丗专丂丆丙专丗 丅专丂丒专丟丄丄业 = 0) { }

	internal ObjectOnDamagePoisonParams 下丕丘丐丆三三万三() { }

	internal float 丐丝丗丑丈世丗与丌() { }

	internal float 丑丅丆三东丏丛丕丅() { }

	internal string 丕丂丐丒丌三丐一丈() { }

	internal void 世丝业七下丕丕丈与(float 丂丛丐丁东不东丛丁) { }

	internal 世丗丂七丒上丗世丞 丘世丞丗丒世七丝专(丙丁丒丆万丕丝丕丞 世一丆世丑丁丝丘丑) { }

	protected Transform 业世万丐丌丙丏一丘(int 丌丟丒一丑丛丝丒丗, byte 丈万不不一东丑专丐) { }

	internal virtual void 丝丐丙丆丁业丗丟世(byte 不丟丏丑丆丄丝丛丑, BaseEquipmentController 丈业丁丄业业上一万) { }

	internal void 丞丅与丘不丅东下不(float 丂一上丘与丑三丕丏) { }

	internal PhotonView 丟三专且不东上一专(丙丁丒丆万丕丝丕丞 世一丆世丑丁丝丘丑) { }

}
