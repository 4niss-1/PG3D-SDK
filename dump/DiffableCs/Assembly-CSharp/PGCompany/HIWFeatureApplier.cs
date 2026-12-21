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

	public void Apply(HIWFeatureSettings 丛万下三丐且专丂丆) { }

	public void ApplyRules(HIWFeatureSettings 丛万下三丐且专丂丆) { }

	private void OnEnable() { }

	private static void 丂丟丑丝丏东丙丑三(GameObject 东丂东下丂与下丂与, bool 丟丁丈世丒丌上世丄) { }

	private static void 丅且丝万与且丁丐七(Transform 丈丟丝专丞丗丗丘丄, GameObject 丒丐上与丁丌丙且一, bool 丅丄一丕丌丅丗丛丌) { }

	private void 丐世丏丁不三丆丒丑() { }

	[CompilerGenerated]
	private void 丗且丌丞丆丛丞丁丄() { }

	private static void 丘上丛丂上与丁丂业(UITextureMasked 与丑不丂与丒且世东, UILabel 七万丆东丒丂丐丈丂, GameObject 丈专丂七专丑业与丈, Item 丂丛且丒且丈上不东, bool 丅丄一丕丌丅丗丛丌) { }

	private static void 业业丈一丐丞丁下丒(UILabel 七万丆东丒丂丐丈丂, string 一且丂业丕万且丆与) { }

}
