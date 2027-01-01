//Type is in global namespace

public class SiegeContainerGUI : MonoBehaviour
{
	public UISprite progressSprite; //Field offset: 0x20
	public UISprite[] colorSprites; //Field offset: 0x28
	public UISprite[] inverseColorSprites; //Field offset: 0x30
	public UISprite fortBackground; //Field offset: 0x38
	public UIWidget lastProgress; //Field offset: 0x40
	public GameObject backwardArrow; //Field offset: 0x48
	public GameObject[] forwardArrows; //Field offset: 0x50
	public UILabel myTeamScore; //Field offset: 0x58
	public UILabel enemyTeamScore; //Field offset: 0x60
	public GameObject checkpointObj; //Field offset: 0x68
	private UISprite[] 七丅丝不丟上世丙丘; //Field offset: 0x70
	public float barWidth; //Field offset: 0x78
	public float progressWidth; //Field offset: 0x7C
	private bool 丘丄丆丅三丅丂丞丈; //Field offset: 0x80
	private bool 丗丌七丄丟丌丙丈丟; //Field offset: 0x81
	private bool 丝一三丕与丌东不丟; //Field offset: 0x82
	private Color 业万丟上七丘丄七丘; //Field offset: 0x84
	private Color 丙丈丛东丕丘万丙三; //Field offset: 0x94
	public TweenColor fortHitTween; //Field offset: 0xA8
	[SerializeField]
	private UILabel _place; //Field offset: 0xB0
	[SerializeField]
	private GameObject _progress; //Field offset: 0xB8

	public SiegeContainerGUI() { }

	private void Awake() { }

	public void SetCheckpointCount(int 丘丙丝与专丆东丞丘) { }

	public void SetTramMoveSpeed(int 三万丈丆丕丒丛上丗, bool 丙丆丙丗丒世三七丘) { }

	public void ShowFortHit() { }

	public void UpdateProgress(丂丆丆丟丕丂丘丄世 丝业丙丁丗丄丕丄丏) { }

	public void UpdateTeam(bool 三东丛世丟丅七世丗) { }

	public void UpdateUI(bool 丟丟三丗业丈丗丘万, int 丒七东丐丘三丁东一, int 丟东不丆且丙丞丒丏, 丂丆丆丟丕丂丘丄世 一万与万丛下不丐丙) { }

	private void 丁丘丅丞丂丘丗丝丛(bool 丙一与且丘丐丙世丝, 丂丆丆丟丕丂丘丄世 丝业丙丁丗丄丕丄丏) { }

	internal void 专丄三丕七下与丘丟(bool 丈且丑丒丙下丑丞丅) { }

	private string 丞世丏丂丛丙丗丆专() { }

}
