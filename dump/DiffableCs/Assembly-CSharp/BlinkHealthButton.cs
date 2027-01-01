//Type is in global namespace

public sealed class BlinkHealthButton : MonoBehaviour
{
	public enum 业丛丘上丅丕专且丗
	{
		Health = 0,
		Ammo = 1,
	}

	internal static bool 东业丅丈业丗丁丛七; //Field offset: 0x0
	public 业丛丘上丅丕专且丗 typeButton; //Field offset: 0x20
	private bool 丂丑丆丒丘上下丟丅; //Field offset: 0x24
	public float timerBlink; //Field offset: 0x28
	public float maxTimerBlink; //Field offset: 0x2C
	public Color blinkColor; //Field offset: 0x30
	public Color unBlinkColor; //Field offset: 0x40
	public bool isBlinkState; //Field offset: 0x50
	public UISprite[] blinkObjs; //Field offset: 0x58
	public bool isBlinkTemp; //Field offset: 0x60
	public UISprite shine; //Field offset: 0x68
	private Player_move_c 不三丗上万丌上与丌; //Field offset: 0x70
	private Color 丘丙丁与下不丕丄丒; //Field offset: 0x78

	public BlinkHealthButton() { }

	private void Start() { }

	private void Update() { }

}
