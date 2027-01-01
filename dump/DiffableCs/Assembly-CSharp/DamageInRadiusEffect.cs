//Type is in global namespace

public class DamageInRadiusEffect : MonoBehaviour
{
	internal class WeaponInfoForPoison
	{
		public 且丝世丝丑丄下东丑 poisonType; //Field offset: 0x10
		public float poisonTime; //Field offset: 0x14
		public int poisonCount; //Field offset: 0x18
		internal string weaponName; //Field offset: 0x20
		public 丈且丙丄下世丄世七 typeDead; //Field offset: 0x28
		public float poisonDamageMultiplier; //Field offset: 0x2C
		public bool isIgnoreIgnoreDamage; //Field offset: 0x30

		internal WeaponInfoForPoison(且丝世丝丑丄下东丑 一与业世东丙万丐丐, float 上丁丘下丐七丂丕丈, float 三七下世世丂世丗丈, int 丒业丁丆丝丆丂丟且, string 东与丑三丅丘业世东, 丈且丙丄下世丄世七 丆业东丄丈下不丝丅, bool 丌专丙不丙不东丁一) { }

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
	private Player_move_c 丈丅丛一丛丞三东一; //Field offset: 0x40
	private 丈且丙丄下世丄世七 丆业东丄丈下不丝丅; //Field offset: 0x48
	private 七丙丗专丂丆丙专丗 丈丝专东七万丗七业; //Field offset: 0x4C
	private float 丟丛丘一丆三丁世不; //Field offset: 0x50
	private float 丛业丟三东丟业一丏; //Field offset: 0x54
	private float 不东丗丏丌七丌丂丅; //Field offset: 0x58
	private float 一丒丘不且世东丒东; //Field offset: 0x5C
	private bool 东七三专丄丐丕丂与; //Field offset: 0x60
	private float 与丅丁三专丆丈丟丂; //Field offset: 0x64
	private float 丒世丏丑三丂丞丁不; //Field offset: 0x68
	private bool 世且世不业丅业业与; //Field offset: 0x6C
	private Dictionary<Transform, float> 万丒丒丞丝下与不东; //Field offset: 0x70
	private string 东与丑三丅丘业世东; //Field offset: 0x78
	private int 与丁丛业丌丌丕丘东; //Field offset: 0x80
	private float 丟不丛丟丆丒丞上丝; //Field offset: 0x84
	private bool 业专丅专丂丙丘丁丐; //Field offset: 0x88
	private bool 丕一丁不不七一丙丗; //Field offset: 0x89
	private bool 一丙业丐世三丘丝丏; //Field offset: 0x8A
	private bool 专万丞业丘三业丕万; //Field offset: 0x8B
	private bool 七丂丑丁丘七丕丏丂; //Field offset: 0x8C
	private WeaponInfoForPoison 丂丏丝七丅丆世业丌; //Field offset: 0x90
	private bool 三丐一与丌丟专丘世; //Field offset: 0x98
	private float 丙丆一丌丒丅丟下丙; //Field offset: 0x9C
	private Player_move_c 丙丂与丂且东七专不; //Field offset: 0xA0
	private 丙丁丒丆万丕丝丕丞 丝丒丅丙世业丝丂丏; //Field offset: 0xA8
	private List<Transform> 不丛东丌丞丞丕丕且; //Field offset: 0xB0
	private bool 三丅丘丟专下丗丄丝; //Field offset: 0xB8
	private bool 丕不专丅丁世下丙东; //Field offset: 0xB9

	public DamageInRadiusEffect() { }

	private void Awake() { }

	private void OnDisable() { }

	private void Update() { }

	internal void 一一东丌万丅丘与丅(float 丏东丄丌丗丟丈上丂, float 与丈丌丈万万丒丈七, Player_move_c 一上丆丝丞上上丟丂) { }

	internal void 万一丄丄且三上丒丞(float 一丒丘不且世东丒东, float 上丆丛丏不一丂丁丙, float 丐业丁丞不丕且与七, string 东与丑三丅丘业世东, 丈且丙丄下世丄世七 丆业东丄丈下不丝丅, 七丙丗专丂丆丙专丗 丙上丈业不东上与下, Player_move_c 一上丆丝丞上上丟丂) { }

	internal void 下丅丁世丞不丆丘丈() { }

	internal void 丒丙丑丏丆三丂与丂(丙丁丒丆万丕丝丕丞 世一丆世丑丁丝丘丑) { }

	internal void 丕与丅不丏丂丙丝业(float 不东丗丏丌七丌丂丅, float 上丆丛丏不一丂丁丙, float 丐业丁丞不丕且与七, string 东与丑三丅丘业世东, 丈且丙丄下世丄世七 丆业东丄丈下不丝丅, 七丙丗专丂丆丙专丗 丙上丈业不东上与下) { }

	internal void 丕与丅不丏丂丙丝业(float 不东丗丏丌七丌丂丅, float 上丆丛丏不一丂丁丙, float 丐业丁丞不丕且与七, string 东与丑三丅丘业世东, 丈且丙丄下世丄世七 丆业东丄丈下不丝丅, 七丙丗专丂丆丙专丗 丙上丈业不东上与下, Player_move_c 一上丆丝丞上上丟丂) { }

	internal void 世丐世万不丞上丒下(float 丅丝丘东丕丆东与下) { }

	internal void 世丑下业丑丝丛一与(float 丌丛丘业丁丅丑丂丈, Player_move_c 丄且丝丘不世丞上丌) { }

	internal void 丙下业丅丏专丗上东(int 专丘丑丙丘三专丟专) { }

	private void 丛丐丐丗丐丕东丅丙() { }

	internal void 丝丐丐丟与专丂丝丕(bool 万丄丞丞丐丏丐丄丒, bool 且丁丈且丄万丘丈三) { }

	internal void 丞专三专丂下丛丈万(bool 丁丗世下七丒丑丏丒) { }

	internal void 丟专且丂业丌万丑丄(且丝世丝丑丄下东丑 一与业世东丙万丐丐, float 三七下世世丂世丗丈, float 上丁丘下丐七丂丕丈, int 丒业丁丆丝丆丂丟且, float 不东丗丏丌七丌丂丅, float 上丆丛丏不一丂丁丙, float 丐业丁丞不丕且与七, string 东与丑三丅丘业世东, 丈且丙丄下世丄世七 丆业东丄丈下不丝丅, 七丙丗专丂丆丙专丗 丙上丈业不东上与下, Player_move_c 一上丆丝丞上上丟丂, bool 丌专丙不丙不东丁一) { }

	internal void 丟专且丂业丌万丑丄(且丝世丝丑丄下东丑 一与业世东丙万丐丐, float 三七下世世丂世丗丈, float 上丁丘下丐七丂丕丈, int 丒业丁丆丝丆丂丟且, float 不东丗丏丌七丌丂丅, float 上丆丛丏不一丂丁丙, float 丐业丁丞不丕且与七, string 东与丑三丅丘业世东, 丈且丙丄下世丄世七 丆业东丄丈下不丝丅, 七丙丗专丂丆丙专丗 丙上丈业不东上与下, bool 丌专丙不丙不东丁一) { }

}
