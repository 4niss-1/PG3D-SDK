namespace Rilisoft;

public class LobbyItemSpeedUpWindow : MonoBehaviour
{
	internal enum 世丞丑世丆东丏丅丘 : int
	{
		Dismiss = 0,
		SpeedUp = 1,
		BuyNow = 2,
	}

	private IDisposable 业丆丘上丛专一丛丅; //Field offset: 0x28
	private 丈丌丗丟万丄丐丛丗 下丒且丁东丙丐专丞; //Field offset: 0x30
	private Action<世丞丑世丆东丏丅丘, 丈丌丗丟万丄丐丛丗, 丈丌丗丟万丄丐丛丗> 丁丙丌丑下丕丐丕丁; //Field offset: 0x38
	private 丈丌丗丟万丄丐丛丗 三丏丄一上与与丈丗; //Field offset: 0x40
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

	private UIBasicSprite 七丂丒专业世丐与下
	{
		private get { } //Length: 107
	}

	private UIBasicSprite 与丄丆丄世一七且业
	{
		private get { } //Length: 107
	}

	public bool 丗世丑丛下丁丑丐丌
	{
		 get { } //Length: 35
	}

	public LobbyItemSpeedUpWindow() { }

	public bool get_IsVisible() { }

	public void Hide() { }

	private void OnApplicationPause(bool 七丟丄一三丆与丏不) { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void Show(丈丌丗丟万丄丐丛丗 七且丝丁一一丗不与, 丈丌丗丟万丄丐丛丗 东丐且丞丈专丘丝丁, Action<世丞丑世丆东丏丅丘, 丈丌丗丟万丄丐丛丗, 丈丌丗丟万丄丐丛丗> 与七世下世丌丑东丐) { }

	public void U_Dismiss() { }

	private void Update() { }

	private void 丄丏丌丞丁丟与丘上() { }

	[CompilerGenerated]
	private void 与丆丗丗不丑丘七丄() { }

	private UIBasicSprite 世与丞丒丝丁丁丟丒() { }

	private void 丛丑丗丈丟丏世七丗() { }

	private UIBasicSprite 丞丏东丐与丄丗丂丑() { }

	private void 丟与丘丈东一丞丌丙(世丞丑世丆东丏丅丘 丁丆丑丝丟丑丄丞丒) { }

}
