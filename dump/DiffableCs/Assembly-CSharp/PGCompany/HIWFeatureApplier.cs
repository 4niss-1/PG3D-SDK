namespace PGCompany;

public class HIWFeatureApplier : MonoBehaviour
{
	[Header("Background")]
	public UISprite bg; //Field offset: 0x20
	public UITexture bgGrad; //Field offset: 0x28
	public UITexture pattern; //Field offset: 0x30
	public UITexture rays1; //Field offset: 0x38
	public UITexture rays2; //Field offset: 0x40
	public UITexture rays3; //Field offset: 0x48
	public UITexture rays4; //Field offset: 0x50
	[Header("Content")]
	public UILabel header; //Field offset: 0x58
	public UILabel header2; //Field offset: 0x60
	public UILabel header3; //Field offset: 0x68
	public UITextureMasked img1; //Field offset: 0x70
	public UILabel text1; //Field offset: 0x78
	public UITextureMasked img2; //Field offset: 0x80
	public UILabel text2; //Field offset: 0x88
	public UITextureMasked img3; //Field offset: 0x90
	public UILabel text3; //Field offset: 0x98
	public UITextureMasked img4; //Field offset: 0xA0
	public UILabel text4; //Field offset: 0xA8
	public UILabel description; //Field offset: 0xB0
	[Header("Rule containers (shown/hidden by content)")]
	public GameObject rule1; //Field offset: 0xB8
	public GameObject rule2; //Field offset: 0xC0
	public GameObject rule3; //Field offset: 0xC8
	public GameObject rule4; //Field offset: 0xD0
	[Header("Rule fx holders (preset ruleFx is spawned here)")]
	public Transform fx1; //Field offset: 0xD8
	public Transform fx2; //Field offset: 0xE0
	public Transform fx3; //Field offset: 0xE8
	public Transform fx4; //Field offset: 0xF0
	[Header("Arrows between rules")]
	public GameObject arrow1; //Field offset: 0xF8
	public GameObject arrow2; //Field offset: 0x100
	public GameObject arrow3; //Field offset: 0x108
	[Header("Layout")]
	public UITable rulesTable; //Field offset: 0x110
	[Header("Feature")]
	public HIWFeatureSettings settings; //Field offset: 0x118

	public HIWFeatureApplier() { }

	public void Apply(HIWFeatureSettings 世丙丂丟丂丂丌七专) { }

	public void ApplyRules(HIWFeatureSettings 世丙丂丟丂丂丌七专) { }

	private void OnEnable() { }

	private static void 七不业一丝丐丏丏上(UITextureMasked 丐万丑下世七上丟东, UILabel 东丄丗丕丆丅丟丌丑, GameObject 三三东专与丗丏丁丝, Item 丂一丈七丈丂且丂丑, bool 三七丂三丄下丞丈丈) { }

	private static void 丄丑丅丄与丐与丑丅(GameObject 七丙丛丕丘七且丒不, bool 业专丅专丂丙丘丁丐) { }

	[CompilerGenerated]
	private void 不丂丄丝丑丛业一丙() { }

	private void 丗不丕丘丏丄丄丛丏() { }

	private static void 丟丅丏下不丈丆丌丁(UILabel 东丄丗丕丆丅丟丌丑, string 丈丟丐与三丕丈万七) { }

	private static void 丟丝世丝三专丛下且(Transform 丞丂三丑丐三丝三与, GameObject 一丂丒丒东下专业丏, bool 三七丂三丄下丞丈丈) { }

}
