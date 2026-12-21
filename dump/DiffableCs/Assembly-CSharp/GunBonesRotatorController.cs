//Type is in global namespace

public class GunBonesRotatorController : MonoBehaviour
{
	private enum 丅丑丒丈一世丞丄丐 : int
	{
		X = 0,
		Y = 1,
		Z = 2,
	}

	[Header("Gun settings")]
	[SerializeField]
	private Transform[] gunBones; //Field offset: 0x20
	[SerializeField]
	private bool invertRotation; //Field offset: 0x28
	[SerializeField]
	private bool invertRotationDouble; //Field offset: 0x29
	[SerializeField]
	private 丅丑丒丈一世丞丄丐 gunRotationAxis; //Field offset: 0x2C
	[SerializeField]
	private bool rotateRight; //Field offset: 0x30
	[Header("Rotation settings")]
	[SerializeField]
	private float gunMaxRotationSpeed; //Field offset: 0x34
	[SerializeField]
	private float gunSpinUpTime; //Field offset: 0x38
	[SerializeField]
	private float gunSpinDownTime; //Field offset: 0x3C
	private float 丞丐专丁不丆业与三; //Field offset: 0x40
	private float 丐七与下丄丟丂东丕; //Field offset: 0x44
	private int 七一丝不下丄丟丝与; //Field offset: 0x48
	private bool 丝七不丁丆丁丙丟一; //Field offset: 0x4C
	private WeaponSounds 丆丌丝不世东不上七; //Field offset: 0x50
	private float 丄上丟七丘不丏与丒; //Field offset: 0x58
	private float 不东丐丆不丗丂丘下; //Field offset: 0x5C
	internal float 一东七下丛业丘与丁; //Field offset: 0x60
	[SerializeField]
	internal bool shouldStopRotationForReloading; //Field offset: 0x64
	public int currentInstantShoot; //Field offset: 0x68
	[Header("Затычка для босса кубика")]
	public bool identityRotation; //Field offset: 0x6C
	private bool 业丏丁上丑下丞丞丂; //Field offset: 0x6D

	public GunBonesRotatorController() { }

	private void LateUpdate() { }

	private void Start() { }

	internal void 丁七丏七世丅丑丄下() { }

	private void 七一不丂不世东上下() { }

	private void 七一不丂不世东上下(Transform 专丟世东丆丆世不丑, bool 丆丕丙七专万下万上 = false) { }

	internal void 万丒与七丝丈业丕丛() { }

	internal void 上丏丛丄丞丝丕丄不() { }

	internal void 且丑一丁与丒三专丁() { }

}
