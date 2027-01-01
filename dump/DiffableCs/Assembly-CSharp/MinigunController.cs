//Type is in global namespace

public class MinigunController : MonoBehaviour
{
	private enum 专丝丗七丏丟丌丁丗
	{
		X = 0,
		Y = 1,
		Z = 2,
	}

	[Header("Gun settings")]
	[SerializeField]
	private Transform gunBone; //Field offset: 0x20
	[SerializeField]
	private Transform gunBoneDouble; //Field offset: 0x28
	[SerializeField]
	private bool invertRotation; //Field offset: 0x30
	[SerializeField]
	private bool invertRotationDouble; //Field offset: 0x31
	[SerializeField]
	private 专丝丗七丏丟丌丁丗 gunRotationAxis; //Field offset: 0x34
	[SerializeField]
	private bool rotateRight; //Field offset: 0x38
	[Header("Rotation settings")]
	[SerializeField]
	private float gunMaxRotationSpeed; //Field offset: 0x3C
	[SerializeField]
	private float gunSpinUpTime; //Field offset: 0x40
	[SerializeField]
	private float gunSpinDownTime; //Field offset: 0x44
	[SerializeField]
	private float beltRotationSpeed; //Field offset: 0x48
	[SerializeField]
	private Material beltMaterial; //Field offset: 0x50
	[Header("Sounds")]
	[SerializeField]
	private AudioClip startSpinUpAudioClip; //Field offset: 0x58
	[SerializeField]
	private AudioClip stopSpinUpAudioClip; //Field offset: 0x60
	[SerializeField]
	private AudioClip loopRotationAudioClip; //Field offset: 0x68
	[SerializeField]
	private float loopRotationSoundMinPitch; //Field offset: 0x70
	[SerializeField]
	private float loopRotationSoundMaxPitch; //Field offset: 0x74
	[SerializeField]
	private float loopRotationSoundFadeThresold; //Field offset: 0x78
	[Header("Instant Minigun")]
	[SerializeField]
	internal bool instantMinigun; //Field offset: 0x7C
	[SerializeField]
	private float[] size; //Field offset: 0x80
	[SerializeField]
	private Transform[] gunBoneOthers; //Field offset: 0x88
	[SerializeField]
	private bool[] invertRotationOthers; //Field offset: 0x90
	private AudioSource 丌丟一丂且丞一与与; //Field offset: 0x98
	private AudioSource 一丌与丕丙丈丑东东; //Field offset: 0xA0
	private float 业与丆不与东丐业世; //Field offset: 0xA8
	private float 万丟世世且三丗丙一; //Field offset: 0xAC
	private int 丁且丈东丙专丛丑丑; //Field offset: 0xB0
	private bool 七丛三丝万丘丐且丂; //Field offset: 0xB4
	private WeaponSounds 丛丙丘丌丄丝丄丕丐; //Field offset: 0xB8
	private float 丛丂丆下一一丑万丂; //Field offset: 0xC0
	private float 丌丈不丙专不丘世丕; //Field offset: 0xC4
	internal float 丒丌丙丗三丈世丘专; //Field offset: 0xC8
	private float 一丅七世上丗丁专丕; //Field offset: 0xCC
	private bool 丝东丄且专不不万丑; //Field offset: 0xD0
	[SerializeField]
	internal bool shouldStopRotationForReloading; //Field offset: 0xD1
	public int currentInstantShoot; //Field offset: 0xD4
	[Header("Затычка для босса кубика")]
	public bool identityRotation; //Field offset: 0xD8
	private bool 丒三丌专丅东七丐丄; //Field offset: 0xD9

	internal float 丐丟丗上丑丑与万丗
	{
		 get { } //Length: 309
	}

	internal bool 丘丌不丁一专一一丏
	{
		 get { } //Length: 32
	}

	public MinigunController() { }

	private void LateUpdate() { }

	private void Start() { }

	internal void 七七丐上丈丐丛丏一() { }

	internal float 万丒丂专丕丞丁丒丘() { }

	internal bool 丈丘丗丛丘下丂丟丟() { }

	internal void 下丙丘丄业丟与七七() { }

	internal void 丐下丌丒三丕丗与丕() { }

	internal void 丐业上丈丗丁七丛丐() { }

	internal void 丕丒东丕丈业东与业() { }

	internal void 丛丟丁业丌万不不丝() { }

	private void 丞万丛丕丄七丁万且() { }

	private void 丞万丛丕丄七丁万且(Transform 世一一丕丕丟丟不丕, bool 丂东丁丒专不东七丝 = false) { }

}
