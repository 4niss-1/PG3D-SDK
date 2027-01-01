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
	private float 不丁丕万丅丑丝七丏; //Field offset: 0x7C
	private bool 丗世世丄丅丂丗丙丘; //Field offset: 0x80
	private Color 丂东丁丒丞三世丅丛; //Field offset: 0x84
	public TweenAlpha aimHitTweenAlpha; //Field offset: 0x98
	public List<UITexture> aimHitSprites; //Field offset: 0xA0
	public List<UITexture> aimHitPlusSprites; //Field offset: 0xA8
	public List<int> crosshairsToSetPlusAimHit; //Field offset: 0xB0
	public Color _aimHitColor; //Field offset: 0xB8
	public Color _aimKillColor; //Field offset: 0xC8
	[SerializeField]
	private Color _aimHeadShotColor; //Field offset: 0xD8
	public UISprite aimRect; //Field offset: 0xE8
	private List<PositionConsider> 七业与丂丙丙丄丛专; //Field offset: 0xF0
	private float 丒东丁专丛丐丟一丒; //Field offset: 0xF8
	[Header("Charge")]
	[SerializeField]
	private GameObject chargeCompleteVfx; //Field offset: 0x100
	[SerializeField]
	private float chargeCompleteVfxLifeTime; //Field offset: 0x108
	[SerializeField]
	private GameObject chargedVfx; //Field offset: 0x110
	private bool 与与丅丘万丆下东丑; //Field offset: 0x118
	private float 丘丆丏丐丕万丂不丁; //Field offset: 0x11C
	private bool 上丗丁万上丏丁万七; //Field offset: 0x120
	private bool 丌丟专专丘丂万丆丁; //Field offset: 0x121
	internal GameObject 专丗一丌丏丆上丑丝; //Field offset: 0x128
	internal GameObject 丛万丐一丅不七丅且; //Field offset: 0x130
	internal GameObject 下丅丄丐上丞丆下不; //Field offset: 0x138
	internal GameObject 丛上丛丅世丘东丒丈; //Field offset: 0x140
	internal GameObject 丑三专七丁丗与一丈; //Field offset: 0x148
	internal GameObject 业丅七丐丏下东丐丛; //Field offset: 0x150
	internal GameObject 丑三丞丛丕丆丙世世; //Field offset: 0x158
	internal GameObject 丅丟与丂丘丞上东丌; //Field offset: 0x160
	internal GameObject 丞不业丆东东与丌丞; //Field offset: 0x168
	private readonly Vector2[] 三丁下业上不丘丙丛; //Field offset: 0x170
	private readonly CrosshairData 丕且丈七丆丒上下丌; //Field offset: 0x178
	private readonly CrosshairData 七丈专东丘且丕丁丘; //Field offset: 0x180
	private bool 东丟七丏丆丂丘不丁; //Field offset: 0x188
	private bool 丅丛丌七三专丅丆丂; //Field offset: 0x189
	private Color 丏业且丟与丞上世三; //Field offset: 0x18C
	private bool 不丛丘上丕东专丁丝; //Field offset: 0x19C
	private bool 丑三丅丘丐业丏丅丟; //Field offset: 0x19D
	private bool 丑下一三丁与东东三; //Field offset: 0x19E
	private Coroutine 与下且丐丂三上丅万; //Field offset: 0x1A0

	public AimCrosshairController() { }

	private void Awake() { }

	private void LateUpdate() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	public void SetCrosshair(WeaponSounds 丛丙丘丌丄丝丄丕丐) { }

	public void SetCrosshairColor(Color 一丁专丄丑专丄七丐) { }

	private bool 一丌丐一世丅东下万(Player_move_c 丘丂三丕与丛东一业) { }

	private static float 一与与丌丏世丗丑且() { }

	private void 丁丕且丂业丘丏世丒() { }

	private void 丁丛七丞专丌不丘丞(CrosshairData 七上业丄丙七三丏下) { }

	private void 七不丌丒一东丏丘不() { }

	private static float 七专丙丟丟丆丁丌丞() { }

	private bool 丆世世丛七丈世业丐() { }

	private void 三且丑丝三东下丗且() { }

	private static float 三丟三丞丈丏下丛丒(Player_move_c 丘丂三丕与丛东一业) { }

	private CrosshairData 不丈丘丘一丑丅三世(WeaponCustomCrosshair 丏上七专丝丟丐丛下) { }

	[CompilerGenerated]
	internal static void 不丛丒七丆丕万丛丑(bool 一丘丂丏丆丙丂三下, bool 专三丁丄丈业丟丁世) { }

	private void 与不丐丅丞丁丝不丂() { }

	private void 丏东丈上与下且下丐(float 丒丝一丒上丑丈下丐) { }

	private void 丐丕丘专下不丄丁且(bool 不丑丘丒丘丈丗丗丐) { }

	internal void 丒下丙丘丑丛丛丁丙(bool 丄丏丅专丞丙世一上, bool 一丛丗业一业丆不丟) { }

	private void 丒与丕丂丌丌丛丌丌() { }

	private void 丗业世丌专丑丕丙丈(WeaponCustomCrosshair 丏上七专丝丟丐丛下) { }

	private void 且丒丕丏丁丆且丛丒() { }

	private void 丙丏丒丏丐七七丅丝() { }

	private void 丛丂一丁丐万丝不万(bool 不丑丘丒丘丈丗丗丐) { }

	private void 东丁丑一丅业丄与丂(Color 万世丌一丝丙上丁上) { }

	internal void 丞丄丁万下丁丒丄下(bool 丗且丟丐万且丘丞丑, bool 丑丌丒与丗丒丄丗下, bool 一丛丗业一业丆不丟 = false) { }

	private void 丞下一万一且业七与(bool 不丑丘丒丘丈丗丗丐) { }

	private void 丞专丁丛东丞专与下(bool 不丑丘丒丘丈丗丗丐) { }

	private void 丞专丘丁丁上丑丛下() { }

	private void 丟下丗三与三业丝且(UISprite 丅且丘业且下上丘与, aimSprite 且丗丘丟世丅丘丘业, bool 丘丅丟丒丐丗七丄丂 = false) { }

}
