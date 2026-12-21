//Type is in global namespace

public class TurretRocketControllerScene : MonoBehaviour
{
	[SerializeField]
	private bool rotateToMoveDirection; //Field offset: 0x20
	private float 丒东且丄一三不专丞; //Field offset: 0x24
	private Rigidbody 丏上丗丑丘丕三丝上; //Field offset: 0x28
	public float splashRadius; //Field offset: 0x30
	internal bool 丑丈丗丟下三丅丙专; //Field offset: 0x34
	internal bool 不丒丈丅业丞丝丄业; //Field offset: 0x35
	internal FortEquipObject 丟丛专与丛丏专丈丐; //Field offset: 0x38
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
	public 世丆业三下丟一丙丈 typeDead; //Field offset: 0x64
	[HideInInspector]
	internal 万丅上丏丈世丙丝丗 丗世三一丌丆丛丁丈; //Field offset: 0x68
	[HideInInspector]
	public float poisonDamageMultipier; //Field offset: 0x6C
	[HideInInspector]
	public int poisonHitsCount; //Field offset: 0x70
	[HideInInspector]
	public float poisonHitsDelay; //Field offset: 0x74
	[HideInInspector]
	internal 万丅上丏丈世丙丝丗 七下且丄丕丌丛一丆; //Field offset: 0x78
	[HideInInspector]
	public float poisonAreaDamageMultipier; //Field offset: 0x7C
	[HideInInspector]
	public float poisonAreaHitsDelay; //Field offset: 0x80
	private AutoAimTurretRocket 丕丙上丝丟丅丌丏下; //Field offset: 0x88
	private Transform 且专专丅与丒丛七业; //Field offset: 0x90
	private float 七上一丐上业专丈丗; //Field offset: 0x98
	private float 丌丄丞丌丄丆不东一; //Field offset: 0x9C

	private float 丟丄丒万专丙且丄丙
	{
		private get { } //Length: 133
	}

	public TurretRocketControllerScene() { }

	private void Awake() { }

	private void OnCollisionEnter(Collision 丐不丌丗丛万丏且专) { }

	internal void SetTarget(Transform 丗丛与丝丂丟业上丗) { }

	private void Update() { }

	private float 丄丙万业丐丏世丕丁() { }

	internal void 丅丕丄丐三七丛三丐(float 万丐丙丝下丛丁丛业) { }

	private void 丑丐丌丑一下七万丙(专东与丐丛丈丌丏丙 丈丑丙业上丘丗七万) { }

	internal void 专丁丑丟丝丙丄丌丄(float 丝丑丄丝丂且丂与一) { }

	internal override bool 丗丐丙丅丛世且丗丁(Player_move_c 且丈丂下万专丆丅丅) { }

	private void 业丒丈业丐丙丅丑丙(Vector3 七万丁丞丒丒丘丛万) { }

	internal void 丝丏下丘丙丅业丄东(万丅上丏丈世丙丝丗 丗世三一丌丆丛丁丈, float 丂专丄丆丆丆丂世丏) { }

}
