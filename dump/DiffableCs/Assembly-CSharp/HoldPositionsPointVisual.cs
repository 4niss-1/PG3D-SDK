//Type is in global namespace

internal sealed class HoldPositionsPointVisual : MonoBehaviour
{
	private enum 丝丞丕丒东丟丅丁业 : int
	{
		NoOwner = 0,
		RedOwner = 1,
		BlueOwner = 2,
		RedCapture = 3,
		BlueCapture = 4,
		RolloutCapture = 5,
		RedOwnerEmptySpot = 6,
		BlueOwnerEmptySpot = 7,
	}

	private enum 丟业丐丐丛丆万世丐 : int
	{
		NoOwner = 0,
		RedOwner = 1,
		BlueOwner = 2,
		UnderDispute = 3,
	}

	private const float 丁世七丝三丗不丘丄; //Field offset: 0x0
	private const float 上丆丈丗且丝丙丞七; //Field offset: 0x0
	[SerializeField]
	private ParticleSystem GlowColumn; //Field offset: 0x20
	[SerializeField]
	private ParticleSystem OutterCircle; //Field offset: 0x28
	[SerializeField]
	private ParticleSystem InnerCircle; //Field offset: 0x30
	[SerializeField]
	private bool YellowIdleLighting; //Field offset: 0x38
	[Header("Glow materials")]
	[SerializeField]
	private Material BlueGlowMaterial; //Field offset: 0x40
	[SerializeField]
	private Material RedGlowMaterial; //Field offset: 0x48
	[SerializeField]
	private Material WhiteGlowMaterial; //Field offset: 0x50
	[SerializeField]
	private Material YellowGlowMaterial; //Field offset: 0x58
	[Header("indication circle")]
	[SerializeField]
	private TextMeshBounds NameText; //Field offset: 0x60
	[SerializeField]
	private TextMesh NameTextOutline; //Field offset: 0x68
	[SerializeField]
	private GameObject RedCircle; //Field offset: 0x70
	[SerializeField]
	private GameObject BlueCircle; //Field offset: 0x78
	[SerializeField]
	private GameObject GrayCircle; //Field offset: 0x80
	[SerializeField]
	private GameObject RedBlueCircle; //Field offset: 0x88
	[SerializeField]
	private GameObject CircleObject; //Field offset: 0x90
	[Header("progress indicators")]
	[SerializeField]
	private ParticleSystem redProgressBar; //Field offset: 0x98
	[SerializeField]
	private ParticleSystem blueProgressBar; //Field offset: 0xA0
	[Header("distance indicators")]
	[SerializeField]
	private GameObject[] distanceObjects; //Field offset: 0xA8
	[SerializeField]
	private TextMesh distanceLabel; //Field offset: 0xB0
	[Header("condition indicators")]
	[SerializeField]
	private TextMesh conditionLabel; //Field offset: 0xB8
	private string 丏七不丑与丝丑不不; //Field offset: 0xC0
	private string 丄丐七万丛业上专丅; //Field offset: 0xC8
	private string 丏丈丞丕丝丒业且一; //Field offset: 0xD0
	private string 三丂丝丕丈丕丕丁与; //Field offset: 0xD8
	private string 丗丝下丝丙丆七丗不; //Field offset: 0xE0
	private float 丄且丙丐上丞丅且丅; //Field offset: 0xE8
	private 丝丞丕丒东丟丅丁业 丛丙万丈业且丞丙万; //Field offset: 0xEC
	private Renderer 一丂东丗东丂丈且丟; //Field offset: 0xF0
	private bool 丛万世下上东丄丞三; //Field offset: 0xF8
	private int 丒东万万丅丛丆且丌; //Field offset: 0xFC
	private float 下丈丄万且丙上丐且; //Field offset: 0x100
	private float 丑丘丗丘丄业丅丙丗; //Field offset: 0x104
	[SerializeField]
	private GameObject lockIcon; //Field offset: 0x108
	private float 与丕丈丗丞丁东丂丆; //Field offset: 0x110
	private float 丄丕丛世丞且丂丛专; //Field offset: 0x114
	private float 丑丂与丛丙丁上七丞; //Field offset: 0x118
	public float circleAlphaAdditionalCoeff; //Field offset: 0x11C
	private string 三三丝丕丗丙丆丟丑; //Field offset: 0x120
	private bool 一丛丟业三丌丐丏七; //Field offset: 0x128
	private bool 东丗丒丕上丝丒七丕; //Field offset: 0x129
	[SerializeField]
	private List<Renderer> interRenderers; //Field offset: 0x130
	[SerializeField]
	private List<TextMeshOutline> interOutlines; //Field offset: 0x138
	private List<Material> 世上专世丁三丞上丁; //Field offset: 0x140

	private bool 丟丏丏丕丁专丈专业
	{
		private get { } //Length: 23
	}

	public HoldPositionsPointVisual() { }

	private void Awake() { }

	public void SetCircleActive(bool 且三业与丅一丐丒丝) { }

	public void SetLocked(bool 专一丅东丏东丅丘与) { }

	private void Start() { }

	private void Update() { }

	internal void 丂且且丄丘丕丆丆丅(string 丒丂丐丘丂三丅丐丕) { }

	internal void 丄丗与丞七丘丝丄丄(float 丒丂丐丘丂三丅丐丕) { }

	internal void 丆丈不丄专丏业万丑(float 丒丄丈丌丘七丐丈丙) { }

	private void 丆业且且三世丏丒丝() { }

	internal void 万上丅业丂一丘丐丗(float 丒丄丈丌丘七丐丈丙) { }

	internal void 不七丐丙七七与上丛() { }

	internal void 与下丝丄丒丐业不丌() { }

	private void 与与与专丈丝丟丏三() { }

	internal void 丒丅丑丅丐丁且世丌(bool 丄且且丈与七三丏丙, bool 业不丄业三丅丂一丈, bool 世丂丏丏丈丁且丙丏, bool 丛丕丌丆丆一丕上丗, bool 且三下东丅丆与且丞, bool 丒东上且万不一东世, float 丞丄下万七丕丝丙世, bool 丐专丗丗世丛丅丕丅 = false) { }

	private void 丗一一三丕丁一丏不(Color 丌丆丗丙专丄东与丕) { }

	private void 丗一一三丕丁一丏不(Color 丌丆丗丙专丄东与丕, Material 丏与丆丁世一丅丂丌) { }

	private void 丗丅东东三丕一丄东() { }

	private void 且丏七与丂丅丂丑丙(float 丒丄丈丌丘七丐丈丙) { }

	private void 世丘丄丈丌丂不下丗() { }

	internal void 世丛不三丈丆丒东丘(float 丒丄丈丌丘七丐丈丙) { }

	private bool 丘七丒下与与丏东丁() { }

	private void 丘丆不丂丐丆丑丘丁(ParticleSystem 丘三三且丙丂丁三下, float 丟丁丆丗丆丂丆与丐) { }

	internal void 丙丂丙丝丗专丌丘丙() { }

	internal void 丝且不世丈丁与万丂(bool 丁业丙丌与丐丘丑一, bool 丘丟业丁一丝丅丅丆, bool 万丑丂丙丏丝丅世业, bool 丒丂丏东丗丌不东丙, bool 且丝上世丟丐丁不丒, bool 一丝丝丅东丌丐业世 = false) { }

	private void 丟丄丙与丝丁万上丟(丟业丐丐丛丆万世丐 专丝丄丐专上丑七丅) { }

}
