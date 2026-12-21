//Type is in global namespace

public class ClickerDetector : MonoBehaviour
{
	public enum 丁丑丟丐丌七丛东丌 : int
	{
		none = 0,
		battle = 1,
		killcam = 2,
		endMatch = 3,
		table = 4,
	}

	private enum 下丈七丙丕丛东丈专 : int
	{
		pattert = 0,
		lowDistanceInLoop = 1,
		lowDistanceInMatch = 2,
		intensityPressButtons = 3,
		emptyPress = 4,
	}

	public enum 且丑丁东丏万丞丙与 : int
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

	public enum 丘丒丗丝丟丅上丗丐 : int
	{
		bonus = 0,
		resetWeapon = 1,
		notResetWeapon = 2,
		emptyClick = 3,
	}

	internal static ClickerDetector 三丄丌丛丏丅与丗丏; //Field offset: 0x0
	internal bool 丏一丝丙丄丒丟下不; //Field offset: 0x20
	internal ClickerDetectorSettings 三东丄三一且丈专丄; //Field offset: 0x28
	internal float 七丘丕丌东丝丛丝万; //Field offset: 0x30
	private List<Int32> 丙丟丏与专丈丟业丟; //Field offset: 0x38
	private 丁丑丟丐丌七丛东丌 丕丒丄丁且与丌丞上; //Field offset: 0x40
	private string 丌与丘不丘丏丏丂丝; //Field offset: 0x48
	private float 一东三丟丆专万与丆; //Field offset: 0x50
	private float 东七下丕丈丆丐丙世; //Field offset: 0x54
	private double 丝丁丏丈世丗下丑与; //Field offset: 0x58
	private Vector3 不丁丐七丐丂丌丄丂; //Field offset: 0x60
	private double 丗世丝不丗三与丗世; //Field offset: 0x70
	private float 丄丟丌丘丕丆丏丌丈; //Field offset: 0x78
	private int 丛三丌丂丒且丝丄丏; //Field offset: 0x7C
	private List<Int32> 丐丁丆丛丝丗七且专; //Field offset: 0x80

	public ClickerDetector() { }

	private void Awake() { }

	private void OnDestroy() { }

	private void Start() { }

	private void Update() { }

	private void 丂不丂一丟丒丌三东(下丈七丙丕丛东丈专 丘丘且世丘丏万下丌, float 丞万丄且丌一专丕丛 = 1) { }

	internal static 且丑丁东丏万丞丙与 七一丗上丑丕丒丈丑(GadgetCategory 丌丌下一丒不丒丌业) { }

	internal void 七丑丕丕丝丕三丞七() { }

	internal void 丄且丕东上丅万一丁(且丑丁东丏万丞丙与 丑丈丈丂丄丟东丁丄) { }

	internal void 世业专七丕世丞丌万() { }

	internal void 丞丙与一业且丏丈专(丁丑丟丐丌七丛东丌 丗万业与三丕丛丞上) { }

}
