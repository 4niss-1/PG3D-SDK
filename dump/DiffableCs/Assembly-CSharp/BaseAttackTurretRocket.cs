//Type is in global namespace

internal class BaseAttackTurretRocket : PGBehaviour
{
	[SerializeField]
	protected bool hasLifeTime; //Field offset: 0x50
	[SerializeField]
	private float lifetime; //Field offset: 0x54
	public float splashRadius; //Field offset: 0x58
	internal bool 丑丈丗丟下三丅丙专; //Field offset: 0x5C
	internal bool 不丒丈丅业丞丝丄业; //Field offset: 0x5D
	internal FortEquipObject 丟丛专与丛丏专丈丐; //Field offset: 0x60
	[Header("Использовать точечное нанесение урона или по зоне")]
	public bool usePointDamage; //Field offset: 0x68
	[Header("Использовать ли эффект взрыва")]
	public bool useExplosionEffect; //Field offset: 0x69
	[SerializeField]
	protected string explosionName; //Field offset: 0x70
	[HideInInspector]
	public string fortObjectName; //Field offset: 0x78
	[Header("Настройки поствзрыва")]
	public GameObject objectAfterDestroy; //Field offset: 0x80
	public float objectAfterDestroyLifetime; //Field offset: 0x88
	[Header("Настройки эффектов")]
	[HideInInspector]
	public 世丆业三下丟一丙丈 typeDead; //Field offset: 0x8C
	[HideInInspector]
	internal 万丅上丏丈世丙丝丗 丗世三一丌丆丛丁丈; //Field offset: 0x90
	[HideInInspector]
	public float poisonDamageMultipier; //Field offset: 0x94
	[HideInInspector]
	public int poisonHitsCount; //Field offset: 0x98
	[HideInInspector]
	public float poisonHitsDelay; //Field offset: 0x9C
	[HideInInspector]
	internal 万丅上丏丈世丙丝丗 七下且丄丕丌丛一丆; //Field offset: 0xA0
	[HideInInspector]
	public float poisonAreaDamageMultipier; //Field offset: 0xA4
	[HideInInspector]
	public float poisonAreaHitsDelay; //Field offset: 0xA8
	protected float 丌丄丞丌丄丆不东一; //Field offset: 0xAC

	protected float 东丏丈且一丏丏世不
	{
		 get { } //Length: 133
	}

	public BaseAttackTurretRocket() { }

	private void OnCollisionEnter(Collision 丐不丌丗丛万丏且专) { }

	private void OnTriggerEnter(Collider 丑丙与与万不世丈三) { }

	private void Update() { }

	protected float 万丏丞丆丈丝丞丕东() { }

	internal override void 万丗丛不丐丂丌丁丑(float 专丆丘丅丗丐丆万一) { }

	internal override void 三丐丙丄丁丒下业丁(FortEquipObject 丝丟丅三丈七业专不, bool 世丕丌业丅丂丗丅且, bool 丑丈丗丟下三丅丙专, bool 不丒丈丅业丞丝丄业) { }

	internal void 专丁丑丟丝丙丄丌丄(float 丝丑丄丝丂且丂与一) { }

	internal override bool 丗丐丙丅丛世且丗丁(Player_move_c 且丈丂下万专丆丅丅) { }

	internal void 丕世业丅世上丝且与(世丆业三下丟一丙丈 丙丒丕丕丙丝丅丗丛, 万丅上丏丈世丙丝丗 丗世三一丌丆丛丁丈, int 丑丅且与七丛丘丟丙, float 丙世丐万丆丅丆不不, float 下万七不东不丑丂万) { }

	protected override void 世丌丝丘丞不专世丒(Collider 丑丙与与万不世丈三) { }

	private void 世丟三丄丏丂上丏丞() { }

	protected override void 业丒丈业丐丙丅丑丙(Vector3 七万丁丞丒丒丘丛万) { }

	internal void 丝丏下丘丙丅业丄东(万丅上丏丈世丙丝丗 丗世三一丌丆丛丁丈, float 丂专丄丆丆丆丂世丏) { }

	protected override void 丞万上丈丌丞不万丏(Collision 丐不丌丗丛万丏且专) { }

}
