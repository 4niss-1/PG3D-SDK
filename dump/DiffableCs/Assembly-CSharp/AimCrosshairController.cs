//Type is in global namespace

public class AimCrosshairController : MonoBehaviour
{
	public UISprite aimUpSprite; //Field offset: 0x20
	public UISprite aimDownSprite; //Field offset: 0x28
	public UISprite aimRightSprite; //Field offset: 0x30
	public UISprite aimLeftSprite; //Field offset: 0x38
	public UISprite aimCenterSprite; //Field offset: 0x40
	public UISprite aimUpLeftSprite; //Field offset: 0x48
	public UISprite aimDownLeftSprite; //Field offset: 0x50
	public UISprite aimDownRightSprite; //Field offset: 0x58
	public UISprite aimUpRightSprite; //Field offset: 0x60
	[Header("Headshot Hitmarker")]
	public GameObject headshotHitmarker; //Field offset: 0x68
	public List<UITexture> headshotHitmarkerSprites; //Field offset: 0x70
	[SerializeField]
	private float headshotHitmarkerLifeTime; //Field offset: 0x78
	private float 三丄不丅丆丞丝丏业; //Field offset: 0x7C
	private bool 与丝丛万丑不丗丁丙; //Field offset: 0x80
	private Color 上上丁专上丂丆东丏; //Field offset: 0x84
	public TweenAlpha aimHitTweenAlpha; //Field offset: 0x98
	public List<UITexture> aimHitSprites; //Field offset: 0xA0
	public List<UITexture> aimHitPlusSprites; //Field offset: 0xA8
	public List<Int32> crosshairsToSetPlusAimHit; //Field offset: 0xB0
	public Color _aimHitColor; //Field offset: 0xB8
	public Color _aimKillColor; //Field offset: 0xC8
	[SerializeField]
	private Color _aimHeadShotColor; //Field offset: 0xD8
	public UISprite aimRect; //Field offset: 0xE8
	private List<PositionConsider> 丄不且不东与丏丘丑; //Field offset: 0xF0
	private float 一丈丝业丆丞丆丘丟; //Field offset: 0xF8
	[Header("Charge")]
	[SerializeField]
	private GameObject chargeCompleteVfx; //Field offset: 0x100
	[SerializeField]
	private float chargeCompleteVfxLifeTime; //Field offset: 0x108
	[SerializeField]
	private GameObject chargedVfx; //Field offset: 0x110
	private bool 丟丙且下七业丟丌丗; //Field offset: 0x118
	private float 丞与丐专且丘七丝丟; //Field offset: 0x11C
	private bool 与丐不丟丅丂专丅业; //Field offset: 0x120
	private bool 下与七业不丟丒上丏; //Field offset: 0x121
	internal GameObject 丝丂丏七丙丝丛丞丟; //Field offset: 0x128
	internal GameObject 丙丗丆丝业一丛七丈; //Field offset: 0x130
	internal GameObject 且丝不三七丈东上丒; //Field offset: 0x138
	internal GameObject 丄与丕丛世三丁丄一; //Field offset: 0x140
	internal GameObject 丌上丁万世不且丄丆; //Field offset: 0x148
	internal GameObject 丌丛丈丄丒丌七丂丅; //Field offset: 0x150
	internal GameObject 万丁上丛丒丅丐上丘; //Field offset: 0x158
	internal GameObject 丄丕丌丅上丌世丂东; //Field offset: 0x160
	internal GameObject 丛三且与丌丅不丞丁; //Field offset: 0x168
	private readonly Vector2[] 丏丞丐七丛丒与下丌; //Field offset: 0x170
	private readonly CrosshairData 丒丈丗丙丙东下与且; //Field offset: 0x178
	private readonly CrosshairData 不世丑丈丛万丌下丐; //Field offset: 0x180
	private bool 丕丌丈丏丟丄丑丁丗; //Field offset: 0x188
	private bool 丛专与且一丅与丄万; //Field offset: 0x189
	private Color 业上与丞丛丘丗与丞; //Field offset: 0x18C
	private bool 丌东且且丑丆丆丈下; //Field offset: 0x19C
	private bool 万丟下丝业万丕一丝; //Field offset: 0x19D
	private bool 丞丑丐丄丂丙丕一上; //Field offset: 0x19E
	private Coroutine 丑上一一丛七丞丄业; //Field offset: 0x1A0

	public AimCrosshairController() { }

	private void Awake() { }

	private void LateUpdate() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	public void SetCrosshair(WeaponSounds 丆丌丝不世东不上七) { }

	public void SetCrosshairColor(Color 丌丆丗丙专丄东与丕) { }

	private static float 一丂丘不丌且丒与下(Player_move_c 且丈丂下万专丆丅丅) { }

	internal void 丁万丟丁丅丁丄丑下(bool 万丄丕丑丁专丆丛丛, bool 丆丗丛下世不丞丄且) { }

	private void 丄世丒上丌丆上专丘() { }

	private void 丄东丟且丂丞丑上丛() { }

	private void 丅丗丛丗丑不丗丞专() { }

	private void 丅丞丘上丗丝丟丗下() { }

	private void 万上丙三与丞丐万丏(Color 不丕丆世东丄丕丄与) { }

	private void 丈丂七丒丐丞丆丐丛(bool 丝丅丂丟与且丆丗丐) { }

	private void 丈下丁万且万丗上业(CrosshairData 业丑丞世丝丟丞丂丕) { }

	private void 丈下上丏丏丝丄丗丅(bool 丝丅丂丟与且丆丗丐) { }

	private void 三丗七与且丆丆丏丘(bool 丝丅丂丟与且丆丗丐) { }

	private void 上丆丝丝丞三丞一丈(bool 丝丅丂丟与且丆丗丐) { }

	private bool 上丒与万丅丁不一东(Player_move_c 且丈丂下万专丆丅丅) { }

	private bool 下丗三业七业丈业丟() { }

	private CrosshairData 下丕世且丕丅丘上丕(WeaponCustomCrosshair 丂丅丂丕世丆下与专) { }

	private void 下世丐丄丛丗丄丗东(float 业丑丞三丒丘丟业与) { }

	private void 丌万丙与与丐丁丑丆(WeaponCustomCrosshair 丂丅丂丕世丆下与专) { }

	private void 丏丈丝丘丄七丏一三(UISprite 丕丞丁东丝丂丌下丆, aimSprite 丂不万丛不且七且一, bool 与世三下七丈世丈一 = false) { }

	private void 丐丂丐丈丅东丄与丄() { }

	[CompilerGenerated]
	internal static void 丑不丅七丟世上丈丐(bool 与丞丂一丕世且万丅, bool 万世且上万丕上丁专) { }

	internal void 丒丄丄丆丑与丆上世(bool 三丏丞丈丁丘三丗丟, bool 丐丅丆丏丅丂世一丆, bool 丆丗丛下世不丞丄且 = false) { }

	private static float 世丅七世丌东一丅丂() { }

	private void 丘丟下一与上且丑丈() { }

	private void 丙丆丗丆丅丕丄丅且() { }

	private void 丝且丝且业与东丏世() { }

	private static float 丞世丐丞不丛丒丘且() { }

}
