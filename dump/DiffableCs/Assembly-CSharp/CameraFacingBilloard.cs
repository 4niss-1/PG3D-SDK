//Type is in global namespace

public class CameraFacingBilloard : PGBehaviour
{
	public static bool allowBacklighting; //Field offset: 0x0
	public bool Invert; //Field offset: 0x50
	private BotHpIndicator 一下丗业不丗不丅七; //Field offset: 0x58
	private bool 丒丅丞丘与丂丟丒丙; //Field offset: 0x60
	[SerializeField]
	private bool UseCustomCamera; //Field offset: 0x61
	[SerializeField]
	private Transform customCamera; //Field offset: 0x68
	public bool onlyYRotation; //Field offset: 0x70
	public bool BacklitBillboard; //Field offset: 0x71
	private Color 丛七且丐丒丞丝不丒; //Field offset: 0x74
	public MeshRenderer billboardRender; //Field offset: 0x88
	public float backlitFadeSpeed; //Field offset: 0x90
	public bool hideByCamouflage; //Field offset: 0x94
	private bool 不丁丅丏丕丗专丛丝; //Field offset: 0x95
	private float 丒丝丙丏丑丗东丛上; //Field offset: 0x98
	private Material 丆丏丘业一且丝丘丕; //Field offset: 0xA0

	[HideInInspector]
	public float 丛丙丂三专一业且不
	{
		 get { } //Length: 9
		 set { } //Length: 173
	}

	public CameraFacingBilloard() { }

	private void Awake() { }

	public void ForceBlockingBacklight(bool 且三业与丅一丐丒丝) { }

	public float get_billboardAlpha() { }

	private void LateUpdate() { }

	public void set_billboardAlpha(float 丒丂丐丘丂三丅丐丕) { }

	private bool 丐与丘丞丈一丏丈丛() { }

	internal void 专丙与丙丞丙丛不丆() { }

	internal void 丘丏与一下丄丛与丛() { }

	internal void 丟丕丞丄丙丂与丞丗() { }

}
