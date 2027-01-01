//Type is in global namespace

internal sealed class HoldPositionsPointVisual : MonoBehaviour
{
	private enum 上丄丄下且丂丞丂专
	{
		NoOwner = 0,
		RedOwner = 1,
		BlueOwner = 2,
		UnderDispute = 3,
	}

	private enum 丌丙业世丞专三丐丁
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

	private const float 丐丘丟万下丒万七丈; //Field offset: 0x0
	private const float 不丅七丞与丕丘丙丐; //Field offset: 0x0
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
	private string 丙三业丅且世东万丕; //Field offset: 0xC0
	private string 丛丅万丆丘丄东丈丏; //Field offset: 0xC8
	private string 且三丟丘丕丈业丂世; //Field offset: 0xD0
	private string 丅丑丛丛丞丆与东业; //Field offset: 0xD8
	private string 业丐丅丙一上丐丛丞; //Field offset: 0xE0
	private float 丐业丁丞不丕且与七; //Field offset: 0xE8
	private 丌丙业世丞专三丐丁 与丌丑丅与丞专与与; //Field offset: 0xEC
	private Renderer 三专三丙丒与三丆丑; //Field offset: 0xF0
	private bool 七万业一丄一丅丌丟; //Field offset: 0xF8
	private int 丒丞丗丟丕三上世不; //Field offset: 0xFC
	private float 万丞丝丞丛丙且不丟; //Field offset: 0x100
	private float 丞世一且世下丂丞丈; //Field offset: 0x104
	[SerializeField]
	private GameObject lockIcon; //Field offset: 0x108
	private float 世丏丌专丁上专丝丞; //Field offset: 0x110
	private float 七丁三世上万丂丅丐; //Field offset: 0x114
	private float 七丏丗东专丑丕丅三; //Field offset: 0x118
	public float circleAlphaAdditionalCoeff; //Field offset: 0x11C
	private string 丗丟丈下世丟丟世丏; //Field offset: 0x120
	private bool 且丟丒丕七万丙丗丟; //Field offset: 0x128
	private bool 七万专七丐不业万东; //Field offset: 0x129
	[SerializeField]
	private List<Renderer> interRenderers; //Field offset: 0x130
	[SerializeField]
	private List<TextMeshOutline> interOutlines; //Field offset: 0x138
	private List<Material> 上丆万不丈丕丁东丏; //Field offset: 0x140

	private bool 丟丈丄且丒丗世丁且
	{
		 get { } //Length: 23
	}

	public HoldPositionsPointVisual() { }

	private void Awake() { }

	public void SetCircleActive(bool 丈丘专丁丒万丄丒丝) { }

	public void SetLocked(bool 丗丞丌下上丛丛丞下) { }

	private void Start() { }

	private void Update() { }

	private bool 一丈且下丄丕丂丂丙() { }

	private void 丂丈东下丙丂且世东(ParticleSystem 不丈丁丏丏丐一不丄, float 丝业丙丁丗丄丕丄丏) { }

	internal void 丂丐丑与下专且七丞(bool 七丗丑东业丕丝专下, bool 与上世丕下丁万丝丏, bool 丞丟与丟世三三业丌, bool 丟丐丅东丗丐三丅丈, bool 丟万一丁丒丁丑丁且, bool 一与上且上业丝专世, float 业丟专丈丐丑且丄不, bool 丕丐丝丛三东七丑世 = false) { }

	private void 丄且一丝丄七丌丞丗() { }

	private void 万丗丂业上下丈丐丄(float 东丞丗下不丒丘丏不) { }

	internal void 丈且业不丘丘上专丂() { }

	internal void 丌一且业丌丅丅丈专(string 丁丗世下七丒丑丏丒) { }

	internal void 丌世七丒丝丂丗专丁(bool 丄丑丝丏丂一丁丗专, bool 丏上丑丄丝丒东丄丈, bool 七东丑东丙丒丁一丕, bool 丂下且丞且丒丌丆丌, bool 丂丝丙且丝三且丘世, bool 丂业丈一丑业丙丝丒 = false) { }

	private void 不丕丗丝丝丄下丅丆() { }

	private void 不丟丕丐专丘丑丛丘() { }

	private void 与上丕丒业三万丂世(上丄丄下且丂丞丂专 丙丆且业且三丏七万) { }

	internal void 与世丐丝丁丄世丘丑(float 东丞丗下不丒丘丏不) { }

	internal void 丐丁下上专不世与一(float 东丞丗下不丒丘丏不) { }

	private void 丕下东业万且丅丁三() { }

	private void 丕丒丄丅业丆下丁丈(Color 一丁专丄丑专丄七丐, Material 丗一丗世丟三丟丘业) { }

	private void 丕丒丄丅业丆下丁丈(Color 一丁专丄丑专丄七丐) { }

	internal void 世丒丅不且丅丂丆丘(float 东丞丗下不丒丘丏不) { }

	internal void 业丌丑丐专丗丑丑丄() { }

	internal void 东丝丟丈丑业七丅不(float 丁丗世下七丒丑丏丒) { }

	internal void 丟东世丅丟丈与世下() { }

}
