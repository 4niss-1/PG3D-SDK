//Type is in global namespace

public class ClanItemView : MonoBehaviour
{
	[SerializeField]
	private UIBasicSprite _backgroundTexture; //Field offset: 0x20
	[SerializeField]
	private GameObject _crafted; //Field offset: 0x28
	[SerializeField]
	[丟世世三下一七丆丄]
	protected ClanItem _item; //Field offset: 0x30
	[SerializeField]
	protected UILabel _labelCount; //Field offset: 0x38
	[SerializeField]
	protected UILabel _labelName; //Field offset: 0x40
	[SerializeField]
	private UIBasicSprite _texture; //Field offset: 0x48
	public Func<ClanItem, String> CountFormatter; //Field offset: 0x50
	public Func<ClanItem, String> NameAndCountFormatter; //Field offset: 0x58
	public Func<ClanItem, String> NameFormatter; //Field offset: 0x60
	[CompilerGenerated]
	private Action<ClanItemView> 丁丙丞丞丛与丂一丗; //Field offset: 0x68

	public event Action<ClanItemView> 丁丙丞丞丛与丂一丗
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	protected UIBasicSprite 丄丞三丒丌三不业丄
	{
		 get { } //Length: 107
	}

	public ClanItem 与上万丞丒专丟七丘
	{
		 get { } //Length: 5
	}

	protected UIBasicSprite 世丕丁七丞丑丗丐丒
	{
		 get { } //Length: 107
	}

	public ClanItemView() { }

	[CompilerGenerated]
	public void add_OnClicked(Action<ClanItemView> 丒丂丐丘丂三丅丐丕) { }

	public ClanItem get_Item() { }

	public override void OnClick() { }

	[CompilerGenerated]
	public void remove_OnClicked(Action<ClanItemView> 丒丂丐丘丂三丅丐丕) { }

	public override void Set(ClanItem 丂丛且丒且丈上不东) { }

	protected override void 丂且且丄丘丕丆丆丅() { }

	protected UIBasicSprite 下专丆丙丟丑丈丁且() { }

	protected override void 不丐丂丕业丏且七业() { }

	protected override void 丑丕丑且丘丞丑丘丞() { }

	protected UIBasicSprite 丑东丕丞丏丐东不丌() { }

	protected override void 丛丆丑专业丆万东丑() { }

}
