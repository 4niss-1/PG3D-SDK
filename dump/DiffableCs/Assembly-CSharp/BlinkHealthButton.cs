//Type is in global namespace

public sealed class BlinkHealthButton : MonoBehaviour
{
	internal enum 与不且丝与专丌丆丞 : int
	{
		Health = 0,
		Ammo = 1,
	}

	internal static bool 不丆丒丁且丄丑丛与; //Field offset: 0x0
	public 与不且丝与专丌丆丞 typeButton; //Field offset: 0x20
	private bool 丒业丗东丁专丕一丗; //Field offset: 0x24
	public float timerBlink; //Field offset: 0x28
	public float maxTimerBlink; //Field offset: 0x2C
	public Color blinkColor; //Field offset: 0x30
	public Color unBlinkColor; //Field offset: 0x40
	public bool isBlinkState; //Field offset: 0x50
	public UISprite[] blinkObjs; //Field offset: 0x58
	public bool isBlinkTemp; //Field offset: 0x60
	public UISprite shine; //Field offset: 0x68
	private Player_move_c 专下不七丌专不下丁; //Field offset: 0x70
	private Color 丝世丒世丈不丏丂丄; //Field offset: 0x78

	public BlinkHealthButton() { }

	private void Start() { }

	private void Update() { }

}
