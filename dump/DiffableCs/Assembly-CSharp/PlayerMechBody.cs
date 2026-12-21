//Type is in global namespace

public class PlayerMechBody : MonoBehaviour
{
	public AudioClip activationSound; //Field offset: 0x20
	public AudioClip stepSound; //Field offset: 0x28
	public AudioClip shootSound; //Field offset: 0x30
	public Transform tpsCamPivot; //Field offset: 0x38
	public Transform tpsCamVisualPivot; //Field offset: 0x40
	public Vector3 cameraPosition; //Field offset: 0x48
	public Vector3 gunCameraPosition; //Field offset: 0x54
	public float gunCameraFieldOfView; //Field offset: 0x60
	[Header("Настройки коллайдера")]
	[SerializeField]
	internal float bodyColliderHeight; //Field offset: 0x64
	[SerializeField]
	internal Vector3 bodyColliderCenter; //Field offset: 0x68
	[SerializeField]
	internal float bodyColliderRadius; //Field offset: 0x74
	[SerializeField]
	internal float characterControllerRadius; //Field offset: 0x78
	public Transform headColliderPivot; //Field offset: 0x80
	[Header("Конец настроек коллайдера")]
	public AudioSource explosionSound; //Field offset: 0x88
	public GameObject activationEffect; //Field offset: 0x90
	public GameObject explosionEffect; //Field offset: 0x98
	[SerializeField]
	internal float nickLabelYPoision; //Field offset: 0xA0
	public GameObject jetpackObject; //Field offset: 0xA8
	public GameObject body; //Field offset: 0xB0
	public GameObject gun; //Field offset: 0xB8
	public GameObject point; //Field offset: 0xC0
	public Renderer bodyRenderer; //Field offset: 0xC8
	public Renderer handsRenderer; //Field offset: 0xD0
	public Renderer gunRenderer; //Field offset: 0xD8
	public Animation bodyAnimation; //Field offset: 0xE0
	public Animation gunAnimation; //Field offset: 0xE8
	public WeaponSounds weapon; //Field offset: 0xF0
	internal 丞丟东丕丞下一丛丘 丂丆丏下丞与世丙万; //Field offset: 0xF8
	public string killChatIcon; //Field offset: 0x100
	public 丅丁丈丈丗与丈丌与 scoreEventOnKill; //Field offset: 0x108
	internal float 七丆丛丒丛丁业丌丗; //Field offset: 0x10C
	internal float 一丂丛东丝丒丁一业; //Field offset: 0x110
	internal float 丈东上丈万丕一一与; //Field offset: 0x114
	public String[] healthSpriteName; //Field offset: 0x118
	internal bool 业丛丒丑丂丑上丒七; //Field offset: 0x120
	private float 丄与东专丂下世丆世; //Field offset: 0x124
	private float 丟与上上世丂七丄丂; //Field offset: 0x128
	private Texture 一上丁丈万丏丁丅且; //Field offset: 0x130
	private Texture 丏七东丌丙一丌丄丟; //Field offset: 0x138
	internal Material 丝与丆丐三专一专丂; //Field offset: 0x140
	internal Material 与丙丙丆七丐丈丌丞; //Field offset: 0x148
	internal Material 丅万丛丙丂世丘七东; //Field offset: 0x150
	internal Shader 丄丆下丛丂下丙业丕; //Field offset: 0x158
	private int 下且丏不业东丕丝丑; //Field offset: 0x160
	private int 专丈业且丟上上丅东; //Field offset: 0x164
	private int 丐不丒与丗下丒一下; //Field offset: 0x168
	[SerializeField]
	private BotHpIndicator _mechHpIndicator; //Field offset: 0x170
	public GadgetArmsRotator armsRotator; //Field offset: 0x178
	[Header("Модификаторы для монстра")]
	[SerializeField]
	internal float jumpModifier; //Field offset: 0x180
	[SerializeField]
	internal float slowdownWhenShootModifier; //Field offset: 0x184
	[SerializeField]
	internal float slowdownTimeWhenShoot; //Field offset: 0x188
	private bool 丌下丌丙丕丌丅丛丂; //Field offset: 0x18C
	private Player_move_c 丟丁不丈下丂丙与丆; //Field offset: 0x190

	internal Player_move_c 且丈丂下万专丆丅丅
	{
		internal get { } //Length: 8
		internal set { } //Length: 268
	}

	public PlayerMechBody() { }

	private void Awake() { }

	private void Update() { }

	internal void 一东丗东业丒丝丟丐() { }

	internal void 丈丟丌不丅上与丆业(Shader 下丛东丂上丑丟丝丅, Color 三万丆与一丗丟丛万) { }

	internal void 下丄丝一与世东丈丌(Player_move_c 丒丂丐丘丂三丅丐丕) { }

	internal void 丌丈丅世丌不丞丌丛(Vector3 丑丅三丝丕下丏七丕) { }

	internal Player_move_c 不专丏三丙丐业丒丐() { }

	internal void 与丁丅专万丐上东不() { }

	internal void 与不丐丘东丌专丒下() { }

	internal void 丗三丆业丗万丘世三() { }

	private void 且丕丂上丝丕丕丒东() { }

	private void 世丐一世东专丆下万() { }

	private void 丙世丌三且世下万丘(Renderer 丁东丈丝三业东丙丗, bool 丅不丒丈一丈且丞丛) { }

	internal void 东上丞丂丘丁一丈丕() { }

	internal void 丝万专丁业七业丌丆(bool 丒丑与丅丕丒上上一, bool 东丗东与万万丆东丐 = false) { }

}
