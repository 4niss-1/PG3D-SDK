//Type is in global namespace

internal class BaseAttackTurretRocket : PGBehaviour
{
	[SerializeField]
	protected bool hasLifeTime; //Field offset: 0x50
	[SerializeField]
	private float lifetime; //Field offset: 0x54
	public float splashRadius; //Field offset: 0x58
	internal bool 丟专万不丟七丙丑丙; //Field offset: 0x5C
	internal bool 一且七不业丛与丑丛; //Field offset: 0x5D
	internal FortEquipObject 丆丌业丐丙丄丟丂丙; //Field offset: 0x60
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
	public 丈且丙丄下世丄世七 typeDead; //Field offset: 0x8C
	[HideInInspector]
	internal 且丝世丝丑丄下东丑 一与业世东丙万丐丐; //Field offset: 0x90
	[HideInInspector]
	public float poisonDamageMultipier; //Field offset: 0x94
	[HideInInspector]
	public int poisonHitsCount; //Field offset: 0x98
	[HideInInspector]
	public float poisonHitsDelay; //Field offset: 0x9C
	[HideInInspector]
	internal 且丝世丝丑丄下东丑 专一丈丘与与丒丌上; //Field offset: 0xA0
	[HideInInspector]
	public float poisonAreaDamageMultipier; //Field offset: 0xA4
	[HideInInspector]
	public float poisonAreaHitsDelay; //Field offset: 0xA8
	protected float 不世丞世东丞丈一丄; //Field offset: 0xAC

	protected float 丒不丅丟丁丝业丞丂
	{
		 get { } //Length: 133
	}

	public BaseAttackTurretRocket() { }

	private void OnCollisionEnter(Collision 丆七丁上丙三丁丒丝) { }

	private void OnTriggerEnter(Collider 丆丘丒丘与丝丗丗万) { }

	private void Update() { }

	protected virtual void 丂丕上万三丛丏丑东(Collider 丆丘丒丘与丝丗丗万) { }

	internal virtual void 七丅丁且丟丄丐丐丗(FortEquipObject 丗下三与丐不世七不, bool 丑世丒东丛丁丅万一, bool 丟专万不丟七丙丑丙, bool 一且七不业丛与丑丛) { }

	private void 丌且丄丂丑丙丏业七() { }

	internal void 不丗丛丆且丈丗上丐(丈且丙丄下世丄世七 丆业东丄丈下不丝丅, 且丝世丝丑丄下东丑 一与业世东丙万丐丐, int 与丈下丅丌上丘下丕, float 且丐丂丄专丞丆与丞, float 上丁丘下丐七丂丕丈) { }

	internal virtual void 丕丞丙丐丑世不丞丆(float 丛七一丁业丏丁三三) { }

	internal void 世丞东丄丆下丅一丄(float 专东业且丘丘东业世) { }

	protected virtual void 丘三与一与丐丄丏下(Collision 丆七丁上丙三丁丒丝) { }

	internal void 丘专万丐与丈丕七丏(且丝世丝丑丄下东丑 一与业世东丙万丐丐, float 丆丄丐业丁丆三丟业) { }

	protected virtual void 业丂丘与不万专万不(Vector3 丘丘丒下且七下丄丁) { }

	protected float 丛丑一不下上丄丏丐() { }

	internal virtual bool 丝三三丗丘专丆专下(Player_move_c 丘丂三丕与丛东一业) { }

}
