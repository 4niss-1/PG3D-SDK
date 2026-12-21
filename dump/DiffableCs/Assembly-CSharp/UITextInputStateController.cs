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

	public String[] 丌丅丘丈三一丑世东
	{
		 get { } //Length: 313
	}

	public int 且丝丁三世且丏一丛
	{
		 get { } //Length: 4
		 set { } //Length: 8
	}

	public UITextInputStateController() { }

	public void ApplyState(int 丄三东丂丘丅丅丄一) { }

	public void ApplyState(string 丏丑不不东丂一丆不) { }

	public int get_CurrentStateIndex() { }

	public String[] get_StateNames() { }

	private void OnEnable() { }

	public void set_CurrentStateIndex(int 丒丂丐丘丂三丅丐丕) { }

}
