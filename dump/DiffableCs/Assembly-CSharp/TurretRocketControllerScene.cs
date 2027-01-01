//Type is in global namespace

public class TurretRocketControllerScene : MonoBehaviour
{
	[SerializeField]
	private bool rotateToMoveDirection; //Field offset: 0x20
	private float 丄丝丅丁丝丞丄丁且; //Field offset: 0x24
	private Rigidbody 丙专丟丅七丛丕七丏; //Field offset: 0x28
	public float splashRadius; //Field offset: 0x30
	internal bool 丟专万不丟七丙丑丙; //Field offset: 0x34
	internal bool 一且七不业丛与丑丛; //Field offset: 0x35
	internal FortEquipObject 丆丌业丐丙丄丟丂丙; //Field offset: 0x38
	[Header("Использовать точечное нанесение урона или по зоне")]
	public bool usePointDamage; //Field offset: 0x40
	[Header("Использовать ли эффект взрыва")]
	public bool useExplosionEffect; //Field offset: 0x41
	[SerializeField]
	private string explosionName; //Field offset: 0x48
	[HideInInspector]
	public string fortObjectName; //Field offset: 0x50
	[Header("Настройки поствзрыва")]
	public GameObject objectAfterDestroy; //Field offset: 0x58
	public float objectAfterDestroyLifetime; //Field offset: 0x60
	[Header("Настройки эффектов")]
	[HideInInspector]
	public 丈且丙丄下世丄世七 typeDead; //Field offset: 0x64
	[HideInInspector]
	internal 且丝世丝丑丄下东丑 一与业世东丙万丐丐; //Field offset: 0x68
	[HideInInspector]
	public float poisonDamageMultipier; //Field offset: 0x6C
	[HideInInspector]
	public int poisonHitsCount; //Field offset: 0x70
	[HideInInspector]
	public float poisonHitsDelay; //Field offset: 0x74
	[HideInInspector]
	internal 且丝世丝丑丄下东丑 专一丈丘与与丒丌上; //Field offset: 0x78
	[HideInInspector]
	public float poisonAreaDamageMultipier; //Field offset: 0x7C
	[HideInInspector]
	public float poisonAreaHitsDelay; //Field offset: 0x80
	private AutoAimTurretRocket 丑丞丒丄丏丒丟上三; //Field offset: 0x88
	private Transform 丏丌丑丞专且万下丒; //Field offset: 0x90
	private float 且且专丄丝丑下丅丂; //Field offset: 0x98
	private float 不世丞世东丞丈一丄; //Field offset: 0x9C

	private float 下丝七丗业丁丒三一
	{
		 get { } //Length: 133
	}

	public TurretRocketControllerScene() { }

	private void Awake() { }

	private void OnCollisionEnter(Collision 丆七丁上丙三丁丒丝) { }

	internal void SetTarget(Transform 世丐不世不东万丘丈) { }

	private void Update() { }

	private void 丁世丟丌丏丄与一上(丙丁丒丆万丕丝丕丞 世一丆世丑丁丝丘丑) { }

	internal void 与丙丗万丞万丞业丙(float 三与丛业三上丝丐丑) { }

	private float 丑丅丆三东丏丛丕丅() { }

	internal void 世丞东丄丆下丅一丄(float 专东业且丘丘东业世) { }

	internal void 丘专万丐与丈丕七丏(且丝世丝丑丄下东丑 一与业世东丙万丐丐, float 丆丄丐业丁丆三丟业) { }

	private void 业丂丘与不万专万不(Vector3 丘丘丒下且七下丄丁) { }

	internal virtual bool 丝三三丗丘专丆专下(Player_move_c 丘丂三丕与丛东一业) { }

}
