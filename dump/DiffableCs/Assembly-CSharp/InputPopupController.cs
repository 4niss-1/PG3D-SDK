//Type is in global namespace

public class InputPopupController : MonoBehaviour
{
	internal struct LocalizedField
	{
		public UILabel target; //Field offset: 0x0
		public string localizationKey; //Field offset: 0x8

	}

	internal enum 丏丏丝三与丛且七丞 : int
	{
		Default = 0,
		Filled = 1,
	}

	private static readonly Color 丕丏丞丐专且且丝上; //Field offset: 0x0
	private static readonly Color 丅丕丁业不万丝丗丕; //Field offset: 0x10
	[Header("Localized Fields")]
	[SerializeField]
	private LocalizedField headerTitle; //Field offset: 0x20
	[SerializeField]
	private LocalizedField sendButton; //Field offset: 0x30
	[SerializeField]
	private LocalizedField inputPlaceholder; //Field offset: 0x40
	[SerializeField]
	private LocalizedField areaPlaceholder; //Field offset: 0x50
	[Header("References")]
	[SerializeField]
	private UISprite sendButtonBg; //Field offset: 0x60
	[SerializeField]
	private UIInput textInput; //Field offset: 0x68
	[SerializeField]
	private UIInput textAreaInput; //Field offset: 0x70
	[SerializeField]
	private GameObject closeIcon; //Field offset: 0x78
	[Header("State")]
	[SerializeField]
	private 丏丏丝三与丛且七丞 currentState; //Field offset: 0x80

	public 丏丏丝三与丛且七丞 三丄丄丝上丒丐专丄
	{
		 get { } //Length: 7
		 set { } //Length: 8
	}

	private static InputPopupController() { }

	public InputPopupController() { }

	public void ApplyLocalization() { }

	public void CheckFilledState() { }

	public 丏丏丝三与丛且七丞 get_CurrentState() { }

	public void OnCloseClick() { }

	private void OnEnable() { }

	public void set_CurrentState(丏丏丝三与丛且七丞 丒丂丐丘丂三丅丐丕) { }

	public void SetState(丏丏丝三与丛且七丞 且专丆丑与丂丟不与) { }

	private void 丒丁丒丕不丆上丘七(LocalizedField 丄丟专东丄丆三丈三) { }

	private static Color 世丐三不丌且丕丁丄(string 丝丂丅丁三丗丗丅丒) { }

}
