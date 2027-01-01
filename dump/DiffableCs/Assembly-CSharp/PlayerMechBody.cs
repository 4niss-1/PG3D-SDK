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
	internal 丄丗且丘丞东三上丝 七丐丘丐丂下丆不专; //Field offset: 0xF8
	public string killChatIcon; //Field offset: 0x100
	public 丂丞不丕丝万万三下 scoreEventOnKill; //Field offset: 0x108
	internal float 下一丕丛丌丆丒丏丙; //Field offset: 0x10C
	internal float 三丗丟丅不业丞丈上; //Field offset: 0x110
	internal float 丝丂丑业业丄丛丄丅; //Field offset: 0x114
	public string[] healthSpriteName; //Field offset: 0x118
	internal bool 丆丗丛与丂丗与丒丅; //Field offset: 0x120
	private float 三丟上丙丕丁一丘丒; //Field offset: 0x124
	private float 丘世世且不业丌万丝; //Field offset: 0x128
	private Texture 丄丗丒且丙世七丂丑; //Field offset: 0x130
	private Texture 丑丄丒丟业丟丝丑丞; //Field offset: 0x138
	internal Material 上丟丁丁丒丅丂丁丕; //Field offset: 0x140
	internal Material 丙丙丙不下丘丑上丄; //Field offset: 0x148
	internal Material 丞丑丐丐丌丒丒丐七; //Field offset: 0x150
	internal Shader 丒业丌世万丌丈七丈; //Field offset: 0x158
	private int 上丌万且业世丞东不; //Field offset: 0x160
	private int 不与下丕世万丑专三; //Field offset: 0x164
	private int 丆丛且上与下丅丈丑; //Field offset: 0x168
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
	private bool 丂丝万万丟东世万业; //Field offset: 0x18C
	private Player_move_c 不丒世丂东丈丑上丟; //Field offset: 0x190

	internal Player_move_c 丘丂三丕与丛东一业
	{
		 get { } //Length: 8
		 set { } //Length: 268
	}

	public PlayerMechBody() { }

	private void Awake() { }

	private void Update() { }

	private void 丂三丞三丏丆丞业不(Renderer 万业丞丄不丄业丑丈, bool 丐丙丛丒丙丞丅丅世) { }

	private void 七东七丗丌业七丒下() { }

	internal Player_move_c 丄丒丒丒丒丟丆丞上() { }

	internal void 丄丞下丙世七丑丙丏() { }

	internal void 丅丞专东世且丒丐且(Vector3 丐丟丒丒丘业丄三丁) { }

	internal void 万丁丙丕专丅万丁丒(Shader 不丅与丟一丆业专丞, Color 丅丏世丂丈丑丌丞丈) { }

	internal void 丈丘七且丟丐上丕与() { }

	internal void 三丒丂且丟丛下丛丒(bool 丙丌丐丅专世丝丙丐, bool 不丕一丏丁不丗东不 = false) { }

	private void 上与不且三丞丞丑东() { }

	internal void 丒丆三下与丘丅丌丙() { }

	internal void 丙丛与丆丒一丗丛不() { }

	internal void 丛丒丅丗丄丑上丈丒(Player_move_c 丁丗世下七丒丑丏丒) { }

	internal void 丞业丂下世丅丕丙世() { }

}
