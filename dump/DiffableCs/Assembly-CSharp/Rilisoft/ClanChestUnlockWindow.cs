namespace Rilisoft;

public class ClanChestUnlockWindow : MonoBehaviour, 丏丆丑且一三不丌丂, 丛与丆丘世丅丌丛丄
{
	[CompilerGenerated]
	private sealed class 丌三丌万且世丟上丒
	{
		public string chestName; //Field offset: 0x10

		public 丌三丌万且世丟上丒() { }

		internal void 丆丘业丈业丙不三上(UILabel l) { }

	}

	[SerializeField]
	private UIBasicSprite _chestTexture; //Field offset: 0x20
	[SerializeField]
	private GameObject _coinObject; //Field offset: 0x28
	[SerializeField]
	private GameObject _gemObject; //Field offset: 0x30
	[SerializeField]
	private List<UILabel> _headerLabels; //Field offset: 0x38
	[SerializeField]
	private UILabel _priceLabel; //Field offset: 0x40
	[SerializeField]
	private UITable _priceTable; //Field offset: 0x48
	private bool 丒下丟丙丙丌丟世万; //Field offset: 0x50
	[CompilerGenerated]
	private Action<bool> 世丐丈丅丆万业丟丘; //Field offset: 0x58

	public event Action<bool> 世丐丈丅丆万业丟丘
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	private UIBasicSprite 丐一且丅业一业丙丙
	{
		 get { } //Length: 107
	}

	public bool 丕三与丂丂万下丏丝
	{
		 get { } //Length: 35
	}

	public ClanChestUnlockWindow() { }

	[CompilerGenerated]
	public void add_OnHide(Action<bool> 丁丗世下七丒丑丏丒) { }

	public bool get___InterfaceEnabled() { }

	public void HideWindow() { }

	[CompilerGenerated]
	public void remove_OnHide(Action<bool> 丁丗世下七丒丑丏丒) { }

	public void Set(丛业丕与世丄丈丏丄 丁丕丐丕丗丞三丝丁) { }

	public void ShowWindow() { }

	public void U_Confirm() { }

	public void U_Dismiss() { }

	private UIBasicSprite 上丑下万三丄丅丅丙() { }

}
