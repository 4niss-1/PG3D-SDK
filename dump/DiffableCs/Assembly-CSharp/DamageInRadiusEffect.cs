//Type is in global namespace

public class DamageInRadiusEffect : MonoBehaviour
{
	public class WeaponInfoForPoison
	{
		public 万丅上丏丈世丙丝丗 poisonType; //Field offset: 0x10
		public float poisonTime; //Field offset: 0x14
		public int poisonCount; //Field offset: 0x18
		internal string weaponName; //Field offset: 0x20
		public 世丆业三下丟一丙丈 typeDead; //Field offset: 0x28
		public float poisonDamageMultiplier; //Field offset: 0x2C
		public bool isIgnoreIgnoreDamage; //Field offset: 0x30

		internal WeaponInfoForPoison(万丅上丏丈世丙丝丗 丗世三一丌丆丛丁丈, float 下万七不东不丑丂万, float 东丑七且丙东丕一丝, int 世丁东丄丘丈与丐丙, string 丕丘专丝万丟丂丐丟, 世丆业三下丟一丙丈 丙丒丕丕丙丝丅丗丛, bool 不世丘丅七丞与丗丏) { }

	}

	[SerializeField]
	private GameObject surfacedEffectObj; //Field offset: 0x20
	[SerializeField]
	private BaseIsInside _isInside; //Field offset: 0x28
	[SerializeField]
	private Transform surfaceEffectRayStartPoint; //Field offset: 0x30
	[SerializeField]
	[Tooltip("Должен ли эффект от surfacedEffectObj стараться появляться на земле, исключая противников (пример Weapon 1606/1775)")]
	private bool isSurfacingEffectShouldShowOnTheGround; //Field offset: 0x38
	[SerializeField]
	[Tooltip("Должен ли эффект от surfacedEffectObj поворачиваться когда попали в противника, относительно точки попадания (YES - Default)")]
	private bool isSurfacingEffectShouldHaveRotation; //Field offset: 0x39
	private Player_move_c 丑丐不不下丛东丏丕; //Field offset: 0x40
	private 世丆业三下丟一丙丈 丙丒丕丕丙丝丅丗丛; //Field offset: 0x48
	private 丟下丆三丈三丞丆三 七丅丕丄丟业丄丒专; //Field offset: 0x4C
	private float 且丙丏丗丈不上万丘; //Field offset: 0x50
	private float 丒丙丝上丏专专七且; //Field offset: 0x54
	private float 东丕不丆与业一丗丕; //Field offset: 0x58
	private float 丌丈东丁丗丑丙丘三; //Field offset: 0x5C
	private bool 下一丝丂一万丄下七; //Field offset: 0x60
	private float 业与且丅丑丘业丙一; //Field offset: 0x64
	private float 丌丈丑丒丕丄丘丌丒; //Field offset: 0x68
	private bool 丆丟丄丛七与丈丏丁; //Field offset: 0x6C
	private Dictionary<Transform, Single> 丐丁业丐丒丒丌丛下; //Field offset: 0x70
	private string 丕丘专丝万丟丂丐丟; //Field offset: 0x78
	private int 万丄丁丙丁丈丛世丈; //Field offset: 0x80
	private float 丛丐万丂丕丗丅世一; //Field offset: 0x84
	private bool 丟丁丈世丒丌上世丄; //Field offset: 0x88
	private bool 丅三不不专丕丅丁丝; //Field offset: 0x89
	private bool 丐东丘上丆丞丐丗业; //Field offset: 0x8A
	private bool 丆丝丙与专丆丆不三; //Field offset: 0x8B
	private bool 东一上丆丑丙丛不丕; //Field offset: 0x8C
	private WeaponInfoForPoison 世丑东丏丐与丙丌丕; //Field offset: 0x90
	private bool 且丏丆丝下丏丟东丑; //Field offset: 0x98
	private float 下丅业丘丑七不丞下; //Field offset: 0x9C
	private Player_move_c 七且丄丅上万上与丗; //Field offset: 0xA0
	private 专东与丐丛丈丌丏丙 下丄三丑丆世不丛丘; //Field offset: 0xA8
	private List<Transform> 七丒丙丒下丐三专丙; //Field offset: 0xB0
	private bool 七丏与一丑专丈丈丐; //Field offset: 0xB8
	private bool 业丙丄三业丏丗丛丙; //Field offset: 0xB9

	public DamageInRadiusEffect() { }

	private void Awake() { }

	private void OnDisable() { }

	private void Update() { }

	internal void 丂丘三丈丌丆丕丟东(float 丌丈东丁丗丑丙丘三, float 专一与丟三下丅丈东, float 丄且丙丐上丞丅且丅, string 丕丘专丝万丟丂丐丟, 世丆业三下丟一丙丈 丙丒丕丕丙丝丅丗丛, 丟下丆三丈三丞丆三 下一丌丕丑丑丅与丅, Player_move_c 丅业世丞上丌丅丛丞) { }

	internal void 丆与丈丌东丂七三丛(float 丏丝业丗东下丁且七, Player_move_c 丛丌专丛丟业丞丈丕) { }

	internal void 万丕丞丑丟丛丛丆丁(bool 丒丂丐丘丂三丅丐丕) { }

	internal void 丈丑丟丗丞丞丁丆丁(float 专丄且丂一一丏丏丒, float 丞丛世万下下丈丈丑, Player_move_c 丅业世丞上丌丅丛丞) { }

	internal void 与丅丙下丂一世七丒(万丅上丏丈世丙丝丗 丗世三一丌丆丛丁丈, float 东丑七且丙东丕一丝, float 下万七不东不丑丂万, int 世丁东丄丘丈与丐丙, float 东丕不丆与业一丗丕, float 专一与丟三下丅丈东, float 丄且丙丐上丞丅且丅, string 丕丘专丝万丟丂丐丟, 世丆业三下丟一丙丈 丙丒丕丕丙丝丅丗丛, 丟下丆三丈三丞丆三 下一丌丕丑丑丅与丅, Player_move_c 丅业世丞上丌丅丛丞, bool 不世丘丅七丞与丗丏) { }

	internal void 与丅丙下丂一世七丒(万丅上丏丈世丙丝丗 丗世三一丌丆丛丁丈, float 东丑七且丙东丕一丝, float 下万七不东不丑丂万, int 世丁东丄丘丈与丐丙, float 东丕不丆与业一丗丕, float 专一与丟三下丅丈东, float 丄且丙丐上丞丅且丅, string 丕丘专丝万丟丂丐丟, 世丆业三下丟一丙丈 丙丒丕丕丙丝丅丗丛, 丟下丆三丈三丞丆三 下一丌丕丑丑丅与丅, bool 不世丘丅七丞与丗丏) { }

	internal void 与丆丐与专丟丕丌丆(int 一丌万丈丝丗不丕丞) { }

	private void 丐万丒丆丂丝丒丘丙() { }

	internal void 丑丆且三下丆丞与丁(专东与丐丛丈丌丏丙 丈丑丙业上丘丗七万) { }

	internal void 丛专丒丟丂丝世一不(float 东丕不丆与业一丗丕, float 专一与丟三下丅丈东, float 丄且丙丐上丞丅且丅, string 丕丘专丝万丟丂丐丟, 世丆业三下丟一丙丈 丙丒丕丕丙丝丅丗丛, 丟下丆三丈三丞丆三 下一丌丕丑丑丅与丅) { }

	internal void 丛专丒丟丂丝世一不(float 东丕不丆与业一丗丕, float 专一与丟三下丅丈东, float 丄且丙丐上丞丅且丅, string 丕丘专丝万丟丂丐丟, 世丆业三下丟一丙丈 丙丒丕丕丙丝丅丗丛, 丟下丆三丈三丞丆三 下一丌丕丑丑丅与丅, Player_move_c 丅业世丞上丌丅丛丞) { }

	internal void 东丙丅上丙丒丈一业() { }

	internal void 丞丏丙丐一下丒且与(float 丛丂丏与上丛丟丒丐) { }

	internal void 丟丞且且丐丘不与不(bool 三丒丂丂丌七丅七丁, bool 丄与丘万万且丕丈丈) { }

}
