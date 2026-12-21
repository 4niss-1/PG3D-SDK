//Type is in global namespace

internal class BaseExplosionObject : MonoBehaviour, 丂丘东丈三丏专丈专
{
	private const string 上世丛七万万丛丝业; //Field offset: 0x0
	private ExplosionObjectRespawnController 一丟丒丑丘上三丐七; //Field offset: 0x20
	public float damagePercent; //Field offset: 0x28
	[Header("Common Effect settings")]
	public GameObject explosionEffect; //Field offset: 0x30
	[Header("Common Settings")]
	public GameObject explosionObject; //Field offset: 0x38
	protected bool 七丝业丏丄一丈业丈; //Field offset: 0x40
	public bool isPoisoning; //Field offset: 0x41
	public bool isSlowdown; //Field offset: 0x42
	protected PhotonView 丙一丝丑下丑丞丈与; //Field offset: 0x48
	public int poisonCount; //Field offset: 0x50
	public float poisonDamageMultiplier; //Field offset: 0x54
	public float poisonTime; //Field offset: 0x58
	public bool isIgnoreIgnoreDamage; //Field offset: 0x5C
	[SerializeField]
	internal 万丅上丏丈世丙丝丗 poisonType; //Field offset: 0x60
	[Header("Common Damage settings")]
	public float radiusExplosion; //Field offset: 0x64
	[Header("Common Damage settings")]
	public float radiusMaxExplosion; //Field offset: 0x68
	[Range(0.01, 10)]
	public float slowdownCoeff; //Field offset: 0x6C
	public float slowdownTime; //Field offset: 0x70
	[CompilerGenerated]
	private Transform <下丁世丈业世且丟业>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private Collider <丅丈下丆与业丏专丟>k__BackingField; //Field offset: 0x80

	internal Collider 丂七丐业丙丙丁七丑
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	internal Transform 丆丈丟下丏丗下丟下
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public BaseExplosionObject() { }

	private void Awake() { }

	private void OnDestroy() { }

	public override bool OnEventFired(byte 丄三东丂丘丅丅丄一, Object[] 丗丐一丕丏丌丕且丐) { }

	public void RunExplosion() { }

	private void Start() { }

	internal void 一丅丗丙丈丁专上世() { }

	[CompilerGenerated]
	internal Collider 丁专一丄丕丈上不三() { }

	private void 丂一丂丒丈丆丐上丛(Transform 丗丛与丝丂丟业上丗, float 且丟专东丆七一丗上, float 丆丗丙丐东丂丛丅丐, float 下丈丛且下且丒万丐, 专东与丐丛丈丌丏丙 与一业丞丂且丆丘丌 = null) { }

	protected bool 丄丘下丝东丌丝一世(Transform 丞丈丗下上丕丈七丕) { }

	[CompilerGenerated]
	private void 丆丈丑丙丑丘与丟丆(Transform 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	private void 丈丝丝业丌丌丅丘丘(Collider 丒丂丐丘丂三丅丐丕) { }

	internal void 下丐丞世丌丐上下丌() { }

	private void 丌与丞七丞丈东丙丏() { }

	protected override void 丐丟且丑丌丑丅丐丝() { }

	[CompilerGenerated]
	internal Transform 专丐丈七丅丌且丆丂() { }

	internal void 专丒万东与丛万业且(专东与丐丛丈丌丏丙 与一业丞丂且丆丘丌) { }

	private void 丕丒上七万丈丅丗且() { }

	internal void 业丆一丐不与丕丄七() { }

	private void 丛丐丝丘丛丈七且丐() { }

	private void 丞下业一丕丒丞东丅(专东与丐丛丈丌丏丙 与一业丞丂且丆丘丌) { }

}
