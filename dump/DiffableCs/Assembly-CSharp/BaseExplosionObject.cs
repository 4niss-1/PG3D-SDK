//Type is in global namespace

internal class BaseExplosionObject : MonoBehaviour, 业丐丌专七丞丙丘丌
{
	private const string 丂丐丌丟且下东丕万; //Field offset: 0x0
	private ExplosionObjectRespawnController 且与与丏上丈丁下丐; //Field offset: 0x20
	public float damagePercent; //Field offset: 0x28
	[Header("Common Effect settings")]
	public GameObject explosionEffect; //Field offset: 0x30
	[Header("Common Settings")]
	public GameObject explosionObject; //Field offset: 0x38
	protected bool 业丅丈业丛丏丄不丑; //Field offset: 0x40
	public bool isPoisoning; //Field offset: 0x41
	public bool isSlowdown; //Field offset: 0x42
	protected PhotonView 丘丐丑丕丈丞丙且丆; //Field offset: 0x48
	public int poisonCount; //Field offset: 0x50
	public float poisonDamageMultiplier; //Field offset: 0x54
	public float poisonTime; //Field offset: 0x58
	public bool isIgnoreIgnoreDamage; //Field offset: 0x5C
	[SerializeField]
	internal 且丝世丝丑丄下东丑 poisonType; //Field offset: 0x60
	[Header("Common Damage settings")]
	public float radiusExplosion; //Field offset: 0x64
	[Header("Common Damage settings")]
	public float radiusMaxExplosion; //Field offset: 0x68
	[Range(0.01, 10)]
	public float slowdownCoeff; //Field offset: 0x6C
	public float slowdownTime; //Field offset: 0x70
	[CompilerGenerated]
	private Transform <丑且东东丂一丆丒丁>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private Collider <丑丞丁下丆东与丏丈>k__BackingField; //Field offset: 0x80

	internal Transform 丄丕丈丂丅丟丄丈七
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	internal Collider 专丅不丕丅丗不一丑
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public BaseExplosionObject() { }

	private void Awake() { }

	private void OnDestroy() { }

	public virtual bool OnEventFired(byte 丒丐丑万丝丗七丕丑, object[] 不丈丘丙丐丆丅一丆) { }

	public void RunExplosion() { }

	private void Start() { }

	private void 七与丑丝上世丑丂丅(丙丁丒丆万丕丝丕丞 丟丌丈丛丘丒丆上丙) { }

	protected virtual void 丅丂东专七丝丛一下() { }

	internal void 三三丄丘专下丈丈上(丙丁丒丆万丕丝丕丞 丟丌丈丛丘丒丆上丙) { }

	[CompilerGenerated]
	private void 下丅不丘且七业上丒(Collider 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	internal Collider 丑丘丈丂丂丙丒一丕() { }

	[CompilerGenerated]
	private void 丒世专丟丂不丕丈万(Transform 丁丗世下七丒丑丏丒) { }

	private void 丗丈丕业与丕与丙下() { }

	private void 丕七丄丘丗且丘丑万(Transform 世丐不世不东万丘丈, float 且丒丅丒三且东七丘, float 不丅丅三不丐一一丂, float 丆丆丂丄丞且丘丂三, 丙丁丒丆万丕丝丕丞 丟丌丈丛丘丒丆上丙 = null) { }

	internal void 丕上丈万丝丐万丑三() { }

	protected bool 世丈上丙三丕上丈且(Transform 上丅不丆不丌丏丘丏) { }

	internal void 世丟丈下与丝与且三() { }

	private void 丛上不丏丐丅且丝丄() { }

	private void 丛丗业业万丏丞不一() { }

	[CompilerGenerated]
	internal Transform 丛丞世丅丁丙丅与专() { }

	internal void 丟丌丟丑丞丂丕万下() { }

}
