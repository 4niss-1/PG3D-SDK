namespace PGCompany.Grenade;

public class AreaPositiveBuff : MonoBehaviour
{
	private enum 与不丛一丒丅世丅丕 : int
	{
		BonusSpeed = 0,
		BonusAttack = 1,
	}

	[Header("Settings effects")]
	[SerializeField]
	private 与不丛一丒丅世丅丕[] arrayAreaPositiveEffec; //Field offset: 0x20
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
	private Player_move_c 丑丐不不下丛东丏丕; //Field offset: 0x40
	private bool 丑万上下七丌丏丟世; //Field offset: 0x48
	private float 丒世丌丝丆丈丌丝丒; //Field offset: 0x4C
	private int 丛七丗丁不东业丌丂; //Field offset: 0x50
	private List<Transform> 七丒丙丒下丐三专丙; //Field offset: 0x58
	private Transform 专一且丕丞与七丄丂; //Field offset: 0x60
	private bool 七丏与一丑专丈丈丐; //Field offset: 0x68
	private bool 业丙丄三业丏丗丛丙; //Field offset: 0x69

	public AreaPositiveBuff() { }

	private void Awake() { }

	private void OnDisable() { }

	private void Update() { }

	private void 上世丞丆丟丈丞且下() { }

	private void 不三丅丁一业丗七丌(Transform 丗丛与丝丂丟业上丗) { }

	internal void 与丆丐与专丟丕丌丆(int 一丌万丈丝丗不丕丞) { }

	private void 且丆丘东丑世世丕丕(Transform 丗丛与丝丂丟业上丗) { }

	internal void 丛专丒丟丂丝世一不(Player_move_c 丅业世丞上丌丅丛丞) { }

}
