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
	private UISprite[] 丛丅业万下丝丕一丁; //Field offset: 0x70
	public float barWidth; //Field offset: 0x78
	public float progressWidth; //Field offset: 0x7C
	private bool 丈一丝七世丈丝丈丙; //Field offset: 0x80
	private bool 丙丆丅丌丗丏上丘世; //Field offset: 0x81
	private bool 丂丑丗专与万上业丕; //Field offset: 0x82
	private Color 丈丏专丛丌一专丆业; //Field offset: 0x84
	private Color 丕丑上丞下不且丙丌; //Field offset: 0x94
	public TweenColor fortHitTween; //Field offset: 0xA8
	[SerializeField]
	private UILabel _place; //Field offset: 0xB0
	[SerializeField]
	private GameObject _progress; //Field offset: 0xB8

	public SiegeContainerGUI() { }

	private void Awake() { }

	public void SetCheckpointCount(int 世丟下丝万丆丂且与) { }

	public void SetTramMoveSpeed(int 万丆丑丐丐丆丌丐丛, bool 丁丅上丌一三丛七且) { }

	public void ShowFortHit() { }

	public void UpdateProgress(业东丘且丕一专专丞 丟丁丆丗丆丂丆与丐) { }

	public void UpdateTeam(bool 丑丌丆东丝三万丗丟) { }

	public void UpdateUI(bool 不与丗丌东丈万上丁, int 丛业丁丗三上东丈丆, int 丂丁东丈丑万丞世三, 业东丘且丕一专专丞 丈下丅丝丞丂一丘业) { }

	private void 上丛丁丐业七丑丞丑(bool 与且丕丘丛万丕丁丂, 业东丘且丕一专专丞 丟丁丆丗丆丂丆与丐) { }

	private string 不三丗丁丘万丒丘丛() { }

	internal void 且丆丘丟丟丅丗丙丝(bool 丈万丛丅丆东万不丘) { }

}
