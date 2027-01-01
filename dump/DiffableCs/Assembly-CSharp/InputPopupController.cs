//Type is in global namespace

public class InputPopupController : MonoBehaviour
{
	public struct LocalizedField
	{
		public UILabel target; //Field offset: 0x0
		public string localizationKey; //Field offset: 0x8

	}

	public enum 世丒丘丞丁丛丄东东
	{
		Default = 0,
		Filled = 1,
	}

	private static readonly Color 专丑三丝丒丕三丒丗; //Field offset: 0x0
	private static readonly Color 东丗不一丈丌丐世上; //Field offset: 0x10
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
	private 世丒丘丞丁丛丄东东 currentState; //Field offset: 0x80

	public 世丒丘丞丁丛丄东东 丈世丆上丝丄丞一万
	{
		 get { } //Length: 7
		 set { } //Length: 8
	}

	private static InputPopupController() { }

	public InputPopupController() { }

	public void ApplyLocalization() { }

	public void CheckFilledState() { }

	public 世丒丘丞丁丛丄东东 get_CurrentState() { }

	public void OnCloseClick() { }

	private void OnEnable() { }

	public void set_CurrentState(世丒丘丞丁丛丄东东 丁丗世下七丒丑丏丒) { }

	public void SetState(世丒丘丞丁丛丄东东 下上丞丐专三丁三丕) { }

	private static Color 丁丁丘东丙万丘丟丙(string 丆丄丙丈万且丏丛且) { }

	private void 丝与丙世且丂丄丂七(LocalizedField 丗一丙专与不丈丌丕) { }

}
