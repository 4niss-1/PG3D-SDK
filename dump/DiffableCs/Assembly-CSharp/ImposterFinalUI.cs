//Type is in global namespace

public class ImposterFinalUI : MonoBehaviour
{
	public enum 丗东丒丁三世七七丂 : int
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
	private List<PlayerIconImposterModeUI> 丟业丄下三一万七丈; //Field offset: 0x50
	private bool 专丗丞丗一丘丛三业; //Field offset: 0x58
	[SerializeField]
	private AudioSource impostersWinsSound; //Field offset: 0x60
	[SerializeField]
	private AudioSource crewmenWinSound; //Field offset: 0x68
	private Dictionary<丗东丒丁三世七七丂, String> 丛下一丘不东丕世丌; //Field offset: 0x70

	public ImposterFinalUI() { }

	private void Awake() { }

	private void LateUpdate() { }

	private void 不世万业丈丘丒丑丕(bool 一且丑丐丝不下东上) { }

	internal void 丐三丆丅上世丆丑丛(丗东丒丁三世七七丂 丆丏世三丂丁东七丈, bool 一且丑丐丝不下东上, bool 丂丟上丝丟业丕与世, List<丅一三丝丅丗丅不三> 丌丌与上丛万丌三丌) { }

}
