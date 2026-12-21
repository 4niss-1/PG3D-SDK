//Type is in global namespace

public class MinigunController : MonoBehaviour
{
	private enum 丅丑丒丈一世丞丄丐 : int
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
	private 丅丑丒丈一世丞丄丐 gunRotationAxis; //Field offset: 0x34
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
	private Single[] size; //Field offset: 0x80
	[SerializeField]
	private Transform[] gunBoneOthers; //Field offset: 0x88
	[SerializeField]
	private Boolean[] invertRotationOthers; //Field offset: 0x90
	private AudioSource 与丑万丘丛丂丗东丅; //Field offset: 0x98
	private AudioSource 世丐丈丂与专丙丆业; //Field offset: 0xA0
	private float 丞丐专丁不丆业与三; //Field offset: 0xA8
	private float 丐七与下丄丟丂东丕; //Field offset: 0xAC
	private int 七一丝不下丄丟丝与; //Field offset: 0xB0
	private bool 丝七不丁丆丁丙丟一; //Field offset: 0xB4
	private WeaponSounds 丆丌丝不世东不上七; //Field offset: 0xB8
	private float 丄上丟七丘不丏与丒; //Field offset: 0xC0
	private float 不东丐丆不丗丂丘下; //Field offset: 0xC4
	internal float 一东七下丛业丘与丁; //Field offset: 0xC8
	private float 丕且丟丄丗丛丒与丌; //Field offset: 0xCC
	private bool 丐丟一丗丒三丄下丌; //Field offset: 0xD0
	[SerializeField]
	internal bool shouldStopRotationForReloading; //Field offset: 0xD1
	public int currentInstantShoot; //Field offset: 0xD4
	[Header("Затычка для босса кубика")]
	public bool identityRotation; //Field offset: 0xD8
	private bool 业丏丁上丑下丞丞丂; //Field offset: 0xD9

	internal bool 丁与下丂丐丕业丅丆
	{
		internal get { } //Length: 32
	}

	internal float 万丂丗一且世丆七丙
	{
		internal get { } //Length: 309
	}

	public MinigunController() { }

	private void LateUpdate() { }

	private void Start() { }

	internal void 丁七丏七世丅丑丄下() { }

	internal float 丂丛丗丛丒丗七丘一() { }

	private void 七一不丂不世东上下() { }

	private void 七一不丂不世东上下(Transform 专丟世东丆丆世不丑, bool 丆丕丙七专万下万上 = false) { }

	internal void 万丒与七丝丈业丕丛() { }

	internal void 上一与业丝下丕丏专() { }

	internal void 上丏丛丄丞丝丕丄不() { }

	internal void 且丑一丁与丒三专丁() { }

	internal bool 世丁丝丕丒丄不丟丘() { }

	internal void 丟与不三丐丘且丕世() { }

}
