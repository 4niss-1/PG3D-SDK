//Type is in global namespace

public class GunBonesRotatorController : MonoBehaviour
{
	private enum 专丝丗七丏丟丌丁丗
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
	private 专丝丗七丏丟丌丁丗 gunRotationAxis; //Field offset: 0x2C
	[SerializeField]
	private bool rotateRight; //Field offset: 0x30
	[Header("Rotation settings")]
	[SerializeField]
	private float gunMaxRotationSpeed; //Field offset: 0x34
	[SerializeField]
	private float gunSpinUpTime; //Field offset: 0x38
	[SerializeField]
	private float gunSpinDownTime; //Field offset: 0x3C
	private float 业与丆不与东丐业世; //Field offset: 0x40
	private float 万丟世世且三丗丙一; //Field offset: 0x44
	private int 丁且丈东丙专丛丑丑; //Field offset: 0x48
	private bool 七丛三丝万丘丐且丂; //Field offset: 0x4C
	private WeaponSounds 丛丙丘丌丄丝丄丕丐; //Field offset: 0x50
	private float 丛丂丆下一一丑万丂; //Field offset: 0x58
	private float 丌丈不丙专不丘世丕; //Field offset: 0x5C
	internal float 丒丌丙丗三丈世丘专; //Field offset: 0x60
	[SerializeField]
	internal bool shouldStopRotationForReloading; //Field offset: 0x64
	public int currentInstantShoot; //Field offset: 0x68
	[Header("Затычка для босса кубика")]
	public bool identityRotation; //Field offset: 0x6C
	private bool 丒三丌专丅东七丐丄; //Field offset: 0x6D

	public GunBonesRotatorController() { }

	private void LateUpdate() { }

	private void Start() { }

	internal void 下丙丘丄业丟与七七() { }

	internal void 丐业上丈丗丁七丛丐() { }

	internal void 丕丒东丕丈业东与业() { }

	internal void 丛丟丁业丌万不不丝() { }

	private void 丞万丛丕丄七丁万且() { }

	private void 丞万丛丕丄七丁万且(Transform 世一一丕丕丟丟不丕, bool 丂东丁丒专不东七丝 = false) { }

}
