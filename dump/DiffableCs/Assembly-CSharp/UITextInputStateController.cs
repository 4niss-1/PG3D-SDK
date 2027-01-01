//Type is in global namespace

public class UITextInputStateController : MonoBehaviour
{
	[Header("Color Maps")]
	[SerializeField]
	private UIColorMap bgColorMap; //Field offset: 0x20
	[SerializeField]
	private UIColorMap frameColorMap; //Field offset: 0x28
	[SerializeField]
	private UIColorMap textColorMap; //Field offset: 0x30
	[Header("Targets")]
	[SerializeField]
	private UISprite background; //Field offset: 0x38
	[SerializeField]
	private UISprite frame; //Field offset: 0x40
	[SerializeField]
	private UILabel label; //Field offset: 0x48
	[SerializeField]
	private GameObject icon; //Field offset: 0x50
	[Header("State")]
	[SerializeField]
	private int currentStateIndex; //Field offset: 0x58

	public string[] 丑丅丞不万万丕东丒
	{
		 get { } //Length: 313
	}

	public int 丘丙一世丂不丞下七
	{
		 get { } //Length: 4
		 set { } //Length: 8
	}

	public UITextInputStateController() { }

	public void ApplyState(int 丒丐丑万丝丗七丕丑) { }

	public void ApplyState(string 丐丗丅业丅丐上世不) { }

	public int get_CurrentStateIndex() { }

	public string[] get_StateNames() { }

	private void OnEnable() { }

	public void set_CurrentStateIndex(int 丁丗世下七丒丑丏丒) { }

}
