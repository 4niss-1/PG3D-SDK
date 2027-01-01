//Type is in global namespace

internal class DamageableObject : MonoBehaviour, 丙丁丒丆万丕丝丕丞, 业丐丌专七丞丙丘丌
{
	[CompilerGenerated]
	private sealed class 丆万且业丏丈万业丅 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public DamageableObject <>4__this; //Field offset: 0x20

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
		public 丆万且业丏丈万业丅(int <>1__state) { }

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
	private Action<DamageableObject> 东丘丌下丂上丕丈丏; //Field offset: 0x20
	[CompilerGenerated]
	private Action<DamageableObject> 丗丈与与丛一丛丕不; //Field offset: 0x28
	[CompilerGenerated]
	private Action 丝丗一丟专丐丟丏丐; //Field offset: 0x30
	[CompilerGenerated]
	private Action 丗丑一上上丁丄丌丛; //Field offset: 0x38
	[CompilerGenerated]
	private Action 丁上万丏丐丕一下丕; //Field offset: 0x40
	[SerializeField]
	private DamageableObjectResist _resist; //Field offset: 0x48
	public bool isEnemyToMe; //Field offset: 0x50
	[SerializeField]
	private float _health; //Field offset: 0x54
	public bool isImmortal; //Field offset: 0x58
	public bool disableOnKill; //Field offset: 0x59
	[CompilerGenerated]
	private float <丈丞三专上丕丌上丘>k__BackingField; //Field offset: 0x5C
	private float 丝丂一丒丁与丛丝丐; //Field offset: 0x60
	private bool 丂且丛专丕丞丌丞丐; //Field offset: 0x64
	[SerializeField]
	private PhotonView _photonView; //Field offset: 0x68
	[SerializeField]
	private BotChangeDamageMaterial _botChangerMaterial; //Field offset: 0x70
	[SerializeField]
	private List<BotChangeDamageMaterial> _listBotChangerMaterials; //Field offset: 0x78
	[SerializeField]
	private bool _useMultipler; //Field offset: 0x80
	[CompilerGenerated]
	private int <丒丐东专丅丁与丂万>k__BackingField; //Field offset: 0x84

	internal event Action 丁上万丏丐丕一下丕
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	internal event Action<DamageableObject> 丗丈与与丛一丛丕不
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	internal event Action 丗丑一上上丁丄丌丛
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	internal event Action<DamageableObject> 东丘丌下丂上丕丈丏
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	internal event Action 丝丗一丟专丐丟丏丐
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public bool 一上丒丗业一丙世业
	{
		 get { } //Length: 3
	}

	public Transform 一丘丕丂与丐丘丅丂
	{
		 get { } //Length: 35
	}

	public int 丁世且与丛丑丗业东
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public float 丆三丐专丅丟丅丙一
	{
		 get { } //Length: 6
	}

	public float 丈丟业上下丗丂业世
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	internal float 且丅专丛丂丛丆世下
	{
		 get { } //Length: 6
	}

	public DamageableObject() { }

	public void ApplyDamage(float 下丝七丗业丁丒三一, 丙丁丒丆万丕丝丕丞 世丈丈下丙丑丁世丂, Collider 业业丐丆专丁东丆三, Vector3 丞丏丐丆业万丙丌丑, 七丙丗专丂丆丙专丗 丅专丂丒专丟丄丄业, 丈且丙丄下世丄世七 丆业东丄丈下不丝丅 = 0, string 东与丑三丅丘业世东 = "", int 丑东丑丝丞三丙与世 = 0, 丅丙丈丙丅丝丙专丒 下丐丏丆丟丌上丌丐 = null) { }

	private void Awake() { }

	public bool get_isLivingTarget() { }

	[CompilerGenerated]
	public float get_LastDamage() { }

	public float get_maxHealth() { }

	[CompilerGenerated]
	public int get_moduleResistShownFrame() { }

	public Transform get_transform() { }

	public void GetDamageRPC(float 丄丄丅丁丙丌丁丞丞, int 丟丌丈丛丘丒丆上丙) { }

	public bool IsDead() { }

	public bool IsEnemyTo(Player_move_c 丘丂三丕与丛东一业) { }

	private void OnDestroy() { }

	public bool OnEventFired(byte 丒丐丑万丝丗七丕丑, object[] 不丈丘丙丐丆丅一丆) { }

	private void OnPhotonPlayerConnected(东丌不丁万万万丒七 丘丂三丕与丛东一业) { }

	[CompilerGenerated]
	public void set_moduleResistShownFrame(int 丁丗世下七丒丑丏丒) { }

	private void Start() { }

	internal void 一丘东三下一丆丆丒(float 丗专丏丟且且丁一世) { }

	internal void 丁丂一丂世丙丌业丆() { }

	[CompilerGenerated]
	internal void 七丕七业丁丙东业上(Action 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	internal void 丄且下业丛丙专专丝(Action<DamageableObject> 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	internal void 丄丛丕七世东与业丅(Action 丁丗世下七丒丑丏丒) { }

	[IteratorStateMachine(typeof(丆万且业丏丈万业丅))]
	private IEnumerator 丆丈丝丐上丙世丄丑() { }

	[CompilerGenerated]
	internal void 万万丟丏丏三世丈丟(Action<DamageableObject> 丁丗世下七丒丑丏丒) { }

	private void 丈一丑丏世丟专丑一(float 丄丄丅丁丙丌丁丞丞) { }

	[CompilerGenerated]
	internal void 丈七丌不丛丞万丗丌(Action 丁丗世下七丒丑丏丒) { }

	internal void 不丁且丕丅三且业七(BotChangeDamageMaterial 一一丕丛专丁丕不丛, List<BotChangeDamageMaterial> 业一七丆丗三丁丕下) { }

	[CompilerGenerated]
	internal void 与不丒丘丌丌不丂丒(Action 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	internal void 专万丈下丕东丐一丅(Action<DamageableObject> 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	internal void 专丗万丅且丗丆丌上(Action 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	internal void 且丕丌世丛上丞且丄(Action<DamageableObject> 丁丗世下七丒丑丏丒) { }

	internal void 丕丄丕丑世丌丑丆丆(float 丗专丏丟且且丁一世) { }

	internal float 丕丏丈丗丂不东丆丟() { }

	[CompilerGenerated]
	internal void 丙七丌万丆与丏丘丝(Action 丁丗世下七丒丑丏丒) { }

	internal void 丛丌丛三一丏专下丙(PhotonView 丘丐丑丕丈丞丙且丆) { }

	private void 丝丏丁丙下且丄七丛(bool 丝七丐丄一丒丐下业) { }

	[CompilerGenerated]
	private void 丞丈丒丄专丒丁七三(float 丁丗世下七丒丑丏丒) { }

	private void 丞丏上上丅东丏丄丁() { }

}
