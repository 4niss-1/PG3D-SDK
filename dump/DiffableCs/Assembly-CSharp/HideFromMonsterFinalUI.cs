//Type is in global namespace

public class HideFromMonsterFinalUI : MonoBehaviour
{
	public enum 丗东丒丁三世七七丂 : int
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
	private bool 专丗丞丗一丘丛三业; //Field offset: 0xB0
	[SerializeField]
	private AudioSource impostersWinsSound; //Field offset: 0xB8
	[SerializeField]
	private AudioSource crewmenWinSound; //Field offset: 0xC0
	private Dictionary<丗东丒丁三世七七丂, String> 丛下一丘不东丕世丌; //Field offset: 0xC8
	private float 丌丗丞与专与与丕东; //Field offset: 0xD0
	private float 丕丗丌东丝上丂万丟; //Field offset: 0xD4

	public HideFromMonsterFinalUI() { }

	private void LateUpdate() { }

	private void Start() { }

	internal void 一丗丌丑丙丘丒万一(float 丑七丕丟业上业东七) { }

	private void 不世万业丈丘丒丑丕(bool 一且丑丐丝不下东上) { }

	internal void 与丛丕丈丝丌丟七丅() { }

	internal void 丐三丆丅上世丆丑丛(丗东丒丁三世七七丂 丆丏世三丂丁东七丈, bool 一且丑丐丝不下东上, bool 丂丟上丝丟业丕与世, List<丅一三丝丅丗丅不三> 丌丌与上丛万丌三丌) { }

}
