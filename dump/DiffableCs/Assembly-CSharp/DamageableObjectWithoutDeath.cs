//Type is in global namespace

internal class DamageableObjectWithoutDeath : MonoBehaviour, 专东与丐丛丈丌丏丙, 丂丘东丈三丏专丈专
{
	[CompilerGenerated]
	private sealed class 丌丈丅丝一丐丅丝丂 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public DamageableObjectWithoutDeath <>4__this; //Field offset: 0x20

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
		public 丌丈丅丝一丐丅丝丂(int <>1__state) { }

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
	private Action<Single> 丗丞丅丐丈丞东丌丝; //Field offset: 0x20
	[SerializeField]
	private PhotonView _photonView; //Field offset: 0x28
	[SerializeField]
	private BotChangeDamageMaterial _botChangerMaterial; //Field offset: 0x30
	[SerializeField]
	private bool enemyForMyPlayerToo; //Field offset: 0x38
	[CompilerGenerated]
	private int <丂丏丏丙丆丐丌丐丗>k__BackingField; //Field offset: 0x3C

	internal event Action<Single> 丗丞丅丐丈丞东丌丝
	{
		[CompilerGenerated]
		internal add { } //Length: 172
		[CompilerGenerated]
		internal remove { } //Length: 172
	}

	public override int 上丏丒三且丐丕丄三
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public override Transform 丌丁丘丁与丞丅上三
	{
		 get { } //Length: 35
	}

	public override bool 丙七丛丁丕丙丙世不
	{
		 get { } //Length: 3
	}

	public override float 业丘七业专丝东丕丏
	{
		 get { } //Length: 4
	}

	public DamageableObjectWithoutDeath() { }

	public override void ApplyDamage(float 丟丄丒万专丙且丄丙, 专东与丐丛丈丌丏丙 丕丂丆丝七专丝丑丅, Collider 业丝上丏万丂丙丒上, Vector3 丅丝丒且东一丐丟丐, 丟下丆三丈三丞丆三 丁丏丒业丘丈丛世丛, 世丆业三下丟一丙丈 丙丒丕丕丙丝丅丗丛 = 0, string 丕丘专丝万丟丂丐丟 = "", int 丙丌丛万丏世丄与丁 = 0, 丂万丐丐上丒一丌丈 丐万丁丕丌下丂丗丁 = null) { }

	public override bool get_isLivingTarget() { }

	public override float get_maxHealth() { }

	[CompilerGenerated]
	public override int get_moduleResistShownFrame() { }

	public override Transform get_transform() { }

	public void GetDamageRPC(float 不七业丕丆上丆丕下) { }

	public override bool IsDead() { }

	public override bool IsEnemyTo(Player_move_c 且丈丂下万专丆丅丅) { }

	private void OnDestroy() { }

	public override bool OnEventFired(byte 丄三东丂丘丅丅丄一, Object[] 丗丐一丕丏丌丕且丐) { }

	[CompilerGenerated]
	public override void set_moduleResistShownFrame(int 丒丂丐丘丂三丅丐丕) { }

	private void Start() { }

	[IteratorStateMachine(typeof(丌丈丅丝一丐丅丝丂))]
	private IEnumerator 丑与不三丛丙丁丈丆() { }

	[CompilerGenerated]
	internal void 丒丒下与东丞七丙不(Action<Single> 丒丂丐丘丂三丅丐丕) { }

	private void 专丑丑丞丗丑七丈丐(float 不七业丕丆上丆丕下) { }

	[CompilerGenerated]
	internal void 丛丒丂丁丐丗专丕丟(Action<Single> 丒丂丐丘丂三丅丐丕) { }

}
