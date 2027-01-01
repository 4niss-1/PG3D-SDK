//Type is in global namespace

public class GliderSettings : MonoBehaviour
{
	public enum 上丅专丒世世丟丞丒
	{
		Glider = 0,
		Wings = 1,
		Sitting = 2,
		Board = 3,
		Cape = 4,
		AeroSuit = 5,
		Windsurf = 6,
	}

	private const string 业一丟丆不一丂丝下; //Field offset: 0x0
	private string 丞一丅丂丅丕丝与与; //Field offset: 0x20
	public 上丅专丒世世丟丞丒 gliderType; //Field offset: 0x28
	public Transform[] trailPoints; //Field offset: 0x30
	[SerializeField]
	internal bool hidePlayer; //Field offset: 0x38
	internal PlayerGliderSettings 丏丒丁与七丐丞下且; //Field offset: 0x40
	internal bool 丗丘丞丂丐世丒三不; //Field offset: 0x48
	private int 丄一且丛下丏丟丁丌; //Field offset: 0x4C
	private int 与丕丘丗丂丒且业丝; //Field offset: 0x50
	private int 三丏丑丟万三丕丏丟; //Field offset: 0x54
	private int 丞丄丟万丞丕东丏丘; //Field offset: 0x58
	private int 丂丗丘丅不丙丞丒丕; //Field offset: 0x5C
	private Animator 丗丕七上上专丌丗丂; //Field offset: 0x60
	private bool 与七丛丕丒丅丆世三; //Field offset: 0x68

	internal string 丅丙万一与丑丕万三
	{
		 get { } //Length: 124
	}

	public GliderSettings() { }

	private void Awake() { }

	private void OnDisable() { }

	private void OnEnable() { }

	internal void 丆业丌丙丈三丌丟丈(float 丙丗丙业丞丟上丈丌, float 丌且下丂丌下世丙丈) { }

	internal string 上专丌且上丟不上下() { }

	private void 丝七一丅丕七与东与(Animator 丙丕丗万丞下不丞专) { }

}
