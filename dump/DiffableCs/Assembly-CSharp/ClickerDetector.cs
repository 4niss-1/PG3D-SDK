//Type is in global namespace

public class ClickerDetector : MonoBehaviour
{
	internal enum 丁专丝一丄一丕一丂
	{
		fire = 1,
		jump = 2,
		reload = 3,
		zoom = 4,
		gadget1 = 5,
		gadget2 = 6,
		gadget3 = 7,
		gadget4 = 8,
		weapon1 = 9,
		weapon2 = 10,
		weapon3 = 11,
		weapon4 = 12,
		weapon5 = 13,
		weapon6 = 14,
		rotateLeft = 15,
		rotateRight = 16,
		rotateUp = 17,
		rotateDown = 18,
		go = 19,
	}

	internal enum 丆不一业丌丆丗下一
	{
		none = 0,
		battle = 1,
		killcam = 2,
		endMatch = 3,
		table = 4,
	}

	private enum 丌丆世丌下东丂七世
	{
		pattert = 0,
		lowDistanceInLoop = 1,
		lowDistanceInMatch = 2,
		intensityPressButtons = 3,
		emptyPress = 4,
	}

	internal enum 丏丝丗丐东丝万丝不
	{
		bonus = 0,
		resetWeapon = 1,
		notResetWeapon = 2,
		emptyClick = 3,
	}

	internal static ClickerDetector 丆丐丗丘与丒丟丛万; //Field offset: 0x0
	internal bool 不上不三七丙丒丌不; //Field offset: 0x20
	internal ClickerDetectorSettings 丙丈三丘丄与丙丁东; //Field offset: 0x28
	internal float 丗丏丆丒丑业专丙东; //Field offset: 0x30
	private List<int> 丂下世丂与专三七丏; //Field offset: 0x38
	private 丆不一业丌丆丗下一 丝上丝丒与一丌丝七; //Field offset: 0x40
	private string 东丝丛丞一三丈丂丕; //Field offset: 0x48
	private float 丂丙不丐三丅丝业且; //Field offset: 0x50
	private float 且丑世丑丏丅东丙七; //Field offset: 0x54
	private double 丝丒三丙丁丗下东且; //Field offset: 0x58
	private Vector3 丕丙丝东一丛丆七上; //Field offset: 0x60
	private double 丂丐丞丕丑丌与上丌; //Field offset: 0x70
	private float 与万丑丁丛上丅丙丕; //Field offset: 0x78
	private int 丅丐丙一三丁丕丟七; //Field offset: 0x7C
	private List<int> 丒与丛下东丌丐丄丗; //Field offset: 0x80

	public ClickerDetector() { }

	private void Awake() { }

	private void OnDestroy() { }

	private void Start() { }

	private void Update() { }

	internal void 一三丛业丁丗丒专丘() { }

	internal void 丄万不丞三一丗丒丐(丆不一业丌丆丗下一 丆七丟丞丂上且下丄) { }

	internal void 丗业丄上丘丐丄下丑() { }

	internal static 丁专丝一丄一丕一丂 丙上东丝丞丞七专丒(GadgetCategory 万下专三丟丗与丒丗) { }

	private void 丛且丒三下丙世丏且(丌丆世丌下东丂七世 丈不丝丏丂下丟七丟, float 丑七且下东不七不东 = 1) { }

	internal void 东丈世丕与丑东万世(丁专丝一丄一丕一丂 丟丝丛上丑不丛丒业) { }

}
