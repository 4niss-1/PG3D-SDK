namespace PGCompany.Grenade;

public class AreaPositiveBuff : MonoBehaviour
{
	private enum 丁丒一七丞丈丒丞丝
	{
		BonusSpeed = 0,
		BonusAttack = 1,
	}

	[Header("Settings effects")]
	[SerializeField]
	private 丁丒一七丞丈丒丞丝[] arrayAreaPositiveEffec; //Field offset: 0x20
	[SerializeField]
	private float radiusDetectTarget; //Field offset: 0x28
	[SerializeField]
	private float oneTimeEffect; //Field offset: 0x2C
	[SerializeField]
	private float bonusSpeedCoeff; //Field offset: 0x30
	[SerializeField]
	private float bonusAttackCoeff; //Field offset: 0x34
	[SerializeField]
	private bool isIncludeOwnPlayer; //Field offset: 0x38
	[SerializeField]
	private bool isIncludeTeammates; //Field offset: 0x39
	[SerializeField]
	private bool isIncludePets; //Field offset: 0x3A
	[SerializeField]
	private bool isIncludeTurrets; //Field offset: 0x3B
	[SerializeField]
	private bool isIncludeVehicles; //Field offset: 0x3C
	[SerializeField]
	private bool isIncludeOwnVehicle; //Field offset: 0x3D
	private Player_move_c 丈丅丛一丛丞三东一; //Field offset: 0x40
	private bool 丁专且丏丁丄一丙丕; //Field offset: 0x48
	private float 丟丂丈丄丗东丌丐丂; //Field offset: 0x4C
	private int 丈丞丑丆丝丟东一丏; //Field offset: 0x50
	private List<Transform> 不丛东丌丞丞丕丕且; //Field offset: 0x58
	private Transform 且与丛丟不丒丏丁东; //Field offset: 0x60
	private bool 三丅丘丟专下丗丄丝; //Field offset: 0x68
	private bool 丕不专丅丁世下丙东; //Field offset: 0x69

	public AreaPositiveBuff() { }

	private void Awake() { }

	private void OnDisable() { }

	private void Update() { }

	private void 丁丞丕丑丗东丛丞且(Transform 世丐不世不东万丘丈) { }

	private void 丄且丘下不上万丞七(Transform 世丐不世不东万丘丈) { }

	private void 丏丝丆东丈七世丘丁() { }

	internal void 丕与丅不丏丂丙丝业(Player_move_c 一上丆丝丞上上丟丂) { }

	internal void 丙下业丅丏专丗上东(int 专丘丑丙丘三专丟专) { }

}
