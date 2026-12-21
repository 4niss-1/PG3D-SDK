//Type is in global namespace

public class GliderSettings : MonoBehaviour
{
	internal enum 东丈世丞专丆丛一与 : int
	{
		Glider = 0,
		Wings = 1,
		Sitting = 2,
		Board = 3,
		Cape = 4,
		AeroSuit = 5,
		Windsurf = 6,
	}

	private const string 丂丈丝世丁丄三丌丕; //Field offset: 0x0
	private string 丒东丝丏专丂专丆且; //Field offset: 0x20
	public 东丈世丞专丆丛一与 gliderType; //Field offset: 0x28
	public Transform[] trailPoints; //Field offset: 0x30
	[SerializeField]
	internal bool hidePlayer; //Field offset: 0x38
	internal PlayerGliderSettings 丝且丕世上七丙丑丌; //Field offset: 0x40
	internal bool 七丆世丙丑东丛丄且; //Field offset: 0x48
	private int 不丗丌丙丆世丌上丌; //Field offset: 0x4C
	private int 不不丐上丆上丟丈丕; //Field offset: 0x50
	private int 丝丝丟丙丛上丏且丞; //Field offset: 0x54
	private int 丟三专丛丅丈且不丆; //Field offset: 0x58
	private int 丄上丛丟专不一丝丟; //Field offset: 0x5C
	private Animator 下丘丒世丏丑丕丕丅; //Field offset: 0x60
	private bool 一一上丅丙丟丘东专; //Field offset: 0x68

	internal string 丗丅丂丆丐七丛上丐
	{
		internal get { } //Length: 124
	}

	public GliderSettings() { }

	private void Awake() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void 丁一上且丒一业与下(Animator 丝丒专东丒丟且上丅) { }

	internal void 东丕丞世丘三丕丐丛(float 万丗丐上业业丟万世, float 一丂世一丟丁东丒丝) { }

	internal string 丟丕丕下东丂丛丈东() { }

}
