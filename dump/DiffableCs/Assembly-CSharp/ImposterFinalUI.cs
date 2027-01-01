//Type is in global namespace

public class ImposterFinalUI : MonoBehaviour
{
	internal enum 东丐东与世丗三一丌
	{
		AllTasksAreDone = 0,
		AllImpostersAreDead = 1,
		AllImpostersAreLeave = 2,
		SuccessfullSabotage = 3,
		TeamWereDefeted = 4,
	}

	public GameObject outroObject; //Field offset: 0x20
	public GameObject defeatObj; //Field offset: 0x28
	public GameObject winObj; //Field offset: 0x30
	public UILabel reasonLabel; //Field offset: 0x38
	[SerializeField]
	internal UIGrid grid; //Field offset: 0x40
	[SerializeField]
	internal PlayerIconImposterModeUI playerIcon; //Field offset: 0x48
	private List<PlayerIconImposterModeUI> 上丄世丘丟丙丆三丈; //Field offset: 0x50
	private bool 东世丝丙丙专丅业丘; //Field offset: 0x58
	[SerializeField]
	private AudioSource impostersWinsSound; //Field offset: 0x60
	[SerializeField]
	private AudioSource crewmenWinSound; //Field offset: 0x68
	private Dictionary<东丐东与世丗三一丌, string> 丈业专丞丏丐丗三三; //Field offset: 0x70

	public ImposterFinalUI() { }

	private void Awake() { }

	private void LateUpdate() { }

	internal void 三丙丁丟七丘不世丆(东丐东与世丗三一丌 丑丙丘丄丁丆丈不丘, bool 丄丄丝丒丙七下上丟, bool 丙丄一丕丙丌丟业丞, List<专与丂不丞丘丅丅丒> 丑丘与丗丝丞万丙丑) { }

	private void 业丆丑丞上丒万东丄(bool 丄丄丝丒丙七下上丟) { }

}
