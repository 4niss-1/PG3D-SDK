//Type is in global namespace

public class ClanItemView : MonoBehaviour
{
	[SerializeField]
	private UIBasicSprite _backgroundTexture; //Field offset: 0x20
	[SerializeField]
	private GameObject _crafted; //Field offset: 0x28
	[SerializeField]
	[三且丅丄专丈且丂丂]
	protected ClanItem _item; //Field offset: 0x30
	[SerializeField]
	protected UILabel _labelCount; //Field offset: 0x38
	[SerializeField]
	protected UILabel _labelName; //Field offset: 0x40
	[SerializeField]
	private UIBasicSprite _texture; //Field offset: 0x48
	public Func<ClanItem, string> CountFormatter; //Field offset: 0x50
	public Func<ClanItem, string> NameAndCountFormatter; //Field offset: 0x58
	public Func<ClanItem, string> NameFormatter; //Field offset: 0x60
	[CompilerGenerated]
	private Action<ClanItemView> 丐一丗世一上下丏东; //Field offset: 0x68

	public event Action<ClanItemView> 丐一丗世一上下丏东
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	protected UIBasicSprite 丛丟东世丈三不上丘
	{
		 get { } //Length: 107
	}

	public ClanItem 东丁上世世上丄丘上
	{
		 get { } //Length: 5
	}

	protected UIBasicSprite 丟专丄业东丌丒且丏
	{
		 get { } //Length: 107
	}

	public ClanItemView() { }

	[CompilerGenerated]
	public void add_OnClicked(Action<ClanItemView> 丁丗世下七丒丑丏丒) { }

	public ClanItem get_Item() { }

	public virtual void OnClick() { }

	[CompilerGenerated]
	public void remove_OnClicked(Action<ClanItemView> 丁丗世下七丒丑丏丒) { }

	public virtual void Set(ClanItem 丂一丈七丈丂且丂丑) { }

	protected UIBasicSprite 丄丈上万丞世万丄丘() { }

	protected virtual void 上丏丁丞丅丅丐一丒() { }

	protected virtual void 丌一且业丌丅丅丈专() { }

	protected virtual void 丗一丒丑丒丂丟丞上() { }

	protected UIBasicSprite 丗丏丙丟丄丑七丘且() { }

	protected virtual void 丙丈业丂不不丏万专() { }

}
