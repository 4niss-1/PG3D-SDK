//Type is in global namespace

public class TeamDuelUI : MonoBehaviour
{
	public TeamDuelPlayerInfo[] blueTeamInfo; //Field offset: 0x20
	public TeamDuelPlayerInfo[] redTeamInfo; //Field offset: 0x28
	public UILabel gameStatusLabel; //Field offset: 0x30
	public UILabel gameStatusLabelEnd; //Field offset: 0x38
	public GameObject startInterface; //Field offset: 0x40
	public GameObject endInterface; //Field offset: 0x48
	public GameObject stickersInterface; //Field offset: 0x50
	public GameObject titleVictory; //Field offset: 0x58
	public GameObject titleDefeat; //Field offset: 0x60
	public GameObject battleBeginLabel; //Field offset: 0x68
	public ButtonHandler nextTeamButton; //Field offset: 0x70
	public ButtonHandler revengeButton; //Field offset: 0x78
	public ButtonHandler competitionButton; //Field offset: 0x80
	public GameObject revengePanel; //Field offset: 0x88
	public UILabel revengeLabel; //Field offset: 0x90
	private Dictionary<String, Int32> 丗业丘世丐一丞丏专; //Field offset: 0x98
	private Dictionary<String, Int32> 丘世丕东丛丈丈东丅; //Field offset: 0xA0
	public int blueIconsCount; //Field offset: 0xA8
	public int redIconsCount; //Field offset: 0xAC
	public GameObject endBackButtons; //Field offset: 0xB0

	public TeamDuelUI() { }

	private void Awake() { }

	public void ShowStartInterface() { }

	private void Update() { }

	internal void 下丄下世七一三丞丏(List<NetworkStartTable> 丄丏丛丄丞与与丗丐, List<NetworkStartTable> 丈丘丈丆下丕万丑一, List<万不丝丐丝丘丈且丌> 下与丟丗业且东丆丟, List<万不丝丐丝丘丈且丌> 丂丌东丝东丄七东专) { }

	internal void 丒丆丅丘丐丛丆下上(bool 丟东丌丄一丕丂三丂, bool 丕七三专丏丛丙东丟) { }

	internal void 专丕丐业三丝业丗东() { }

	internal void 且丅丐上上且丗丆丄() { }

	internal void 且丙业下丄与丅且丈() { }

	internal void 丕丘一丞世世且丄与() { }

	internal void 世丒丐丐世世丄丝丐(bool 丟丁丈世丒丌上世丄) { }

	internal void 丙下丞丈丐丏丛丝丘(TeamDuelPlayerIcon[] 七上与万丞丕丒不丆, TeamDuelPlayerIcon[] 上丑万丄下丛丘丄七) { }

	private void 业丝丞丆专丞丝下丁(object 丈丌与东不丁丌丏东, EventArgs 世与丄不丕上世丄丆) { }

	private void 东丅丕丂且丙业丆丌(object 丈丌与东不丁丌丏东, EventArgs 世与丄不丕上世丄丆) { }

	private void 东丑一万丘下丌下丕() { }

	internal void 丞世世一丘丄丟丑一() { }

	internal void 丟丒丈一且丅丏丅丒(string 下不一下丑丂上丆世) { }

}
