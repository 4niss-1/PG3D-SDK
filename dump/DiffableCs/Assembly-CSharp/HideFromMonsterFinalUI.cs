//Type is in global namespace

public class HideFromMonsterFinalUI : MonoBehaviour
{
	internal enum 东丐东与世丗三一丌
	{
		AllTasksAreDone = 0,
		AllImpostersAreDead = 1,
		AllImpostersAreLeave = 2,
		SuccessfullSabotage = 3,
		TeamWereDefeted = 4,
		Timer = 5,
	}

	public GameObject containerThreeD; //Field offset: 0x20
	public GameObject containerTwoD; //Field offset: 0x28
	public GameObject containerVictory; //Field offset: 0x30
	public GameObject containerDefeat; //Field offset: 0x38
	public GameObject bgVictory; //Field offset: 0x40
	public GameObject bgDefeat; //Field offset: 0x48
	public GameObject semiHeaderVictoryCrew; //Field offset: 0x50
	public GameObject semiHeaderVictoryMonster; //Field offset: 0x58
	public GameObject semiHeaderDefeatCrew; //Field offset: 0x60
	public GameObject semiHeaderDefeatMonster; //Field offset: 0x68
	public GameObject outroObject; //Field offset: 0x70
	public GameObject defeatObj; //Field offset: 0x78
	public GameObject winObj; //Field offset: 0x80
	public UILabel[] reasonLabel; //Field offset: 0x88
	[SerializeField]
	private GameObject[] teeth; //Field offset: 0x90
	[SerializeField]
	internal HFMCharactersGrid charactersGrid; //Field offset: 0x98
	[SerializeField]
	internal UIGrid grid; //Field offset: 0xA0
	[SerializeField]
	internal PlayerIconImposterModeUI playerIcon; //Field offset: 0xA8
	private bool 东世丝丙丙专丅业丘; //Field offset: 0xB0
	[SerializeField]
	private AudioSource impostersWinsSound; //Field offset: 0xB8
	[SerializeField]
	private AudioSource crewmenWinSound; //Field offset: 0xC0
	private Dictionary<东丐东与世丗三一丌, string> 丈业专丞丏丐丗三三; //Field offset: 0xC8
	private float 丙专丒丄一丙三丆丞; //Field offset: 0xD0
	private float 丄丟丛丝三丅丌丒丏; //Field offset: 0xD4

	public HideFromMonsterFinalUI() { }

	private void LateUpdate() { }

	private void Start() { }

	internal void 三上丗与丞不丙丛东() { }

	internal void 三丙丁丟七丘不世丆(东丐东与世丗三一丌 丑丙丘丄丁丆丈不丘, bool 丄丄丝丒丙七下上丟, bool 丙丄一丕丙丌丟业丞, List<专与丂不丞丘丅丅丒> 丑丘与丗丝丞万丙丑) { }

	internal void 丏丂丒丁丄丗丘丙一(float 万丅丄丛万专丘丕三) { }

	private void 业丆丑丞上丒万东丄(bool 丄丄丝丒丙七下上丟) { }

}
