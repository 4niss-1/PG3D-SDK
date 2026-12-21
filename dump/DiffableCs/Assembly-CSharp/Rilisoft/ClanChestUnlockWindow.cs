namespace Rilisoft;

public class ClanChestUnlockWindow : MonoBehaviour, 丘丟万丑下专丂与东, 丐一丟丅丞三下与丌
{
	[CompilerGenerated]
	private sealed class 丑世丒丂丈丝丝东丐
	{
		public string chestName; //Field offset: 0x10

		public 丑世丒丂丈丝丝东丐() { }

		internal void 丕丌上丄丂丈丝与丄(UILabel l) { }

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
	private bool 不且丒上万丐业一丝; //Field offset: 0x50
	[CompilerGenerated]
	private Action<Boolean> 东下七丑不一七一丞; //Field offset: 0x58

	public event Action<Boolean> 东下七丑不一七一丞
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public override bool 丁丘东丑丅丙丒丂丘
	{
		 get { } //Length: 35
	}

	private UIBasicSprite 七丌丝与丟丂丑世丘
	{
		private get { } //Length: 107
	}

	public ClanChestUnlockWindow() { }

	[CompilerGenerated]
	public void add_OnHide(Action<Boolean> 丒丂丐丘丂三丅丐丕) { }

	public override bool get___InterfaceEnabled() { }

	public override void HideWindow() { }

	[CompilerGenerated]
	public void remove_OnHide(Action<Boolean> 丒丂丐丘丂三丅丐丕) { }

	public void Set(丁丁业丏丌丟丒一丒 丕七丏丞丕丏业丗万) { }

	public override void ShowWindow() { }

	public void U_Confirm() { }

	public void U_Dismiss() { }

	private UIBasicSprite 三丁丒下丝丟丞上不() { }

}
