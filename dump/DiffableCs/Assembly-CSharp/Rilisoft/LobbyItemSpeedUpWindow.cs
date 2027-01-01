namespace Rilisoft;

public class LobbyItemSpeedUpWindow : MonoBehaviour
{
	public enum 万世丌万三下东丈丆
	{
		Dismiss = 0,
		SpeedUp = 1,
		BuyNow = 2,
	}

	private IDisposable 丆丟丄丗丌东业不上; //Field offset: 0x28
	private 业丘丕一丂万与丑下 丑丂一丒三一万丌下; //Field offset: 0x30
	private Action<万世丌万三下东丈丆, 业丘丕一丂万与丑下, 业丘丕一丂万与丑下> 丘丛丂丄丅丝丂与丟; //Field offset: 0x38
	private 业丘丕一丂万与丑下 丗丞业丛不丂丘丌丈; //Field offset: 0x40
	[SerializeField]
	private UILabel _labelSpeedUpItemName; //Field offset: 0x48
	[SerializeField]
	private UILabel _labelSpeedUpTimeLeft; //Field offset: 0x50
	[SerializeField]
	private UIBasicSprite _textureSpeedUpItem; //Field offset: 0x58
	[SerializeField]
	private UILabel _labelBuyItemName; //Field offset: 0x60
	[SerializeField]
	private UIBasicSprite _textureBuyItem; //Field offset: 0x68
	[SerializeField]
	private PriceView _btnSpeedUp; //Field offset: 0x70
	[SerializeField]
	private PriceView _btnBuy; //Field offset: 0x78

	private UIBasicSprite 丄下丆丂丝与业丏世
	{
		 get { } //Length: 107
	}

	public bool 丗丛七世东丅丅不丒
	{
		 get { } //Length: 35
	}

	private UIBasicSprite 且丄不丟丝丄丅丘世
	{
		 get { } //Length: 107
	}

	public LobbyItemSpeedUpWindow() { }

	public bool get_IsVisible() { }

	public void Hide() { }

	private void OnApplicationPause(bool 三丆丟世东丞专不丕) { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void Show(业丘丕一丂万与丑下 丐丏丞丙丛下业丁业, 业丘丕一丂万与丑下 专与丆丘世丗业且丝, Action<万世丌万三下东丈丆, 业丘丕一丂万与丑下, 业丘丕一丂万与丑下> 丂丘丙专万丏世丁专) { }

	public void U_Dismiss() { }

	private void Update() { }

	[CompilerGenerated]
	private void 下丟三与丁丆东丟丈() { }

	private UIBasicSprite 不丞丄丈丞与丗丆专() { }

	private UIBasicSprite 专丕丁一丆下丒丑丂() { }

	private void 丗丅与下丗丝丒丞东() { }

	private void 世且世丅丕业丂丘丄(万世丌万三下东丈丆 万丁丘三丅三丛丙世) { }

	private void 世丟丏丗丙丈下丟丏() { }

}
