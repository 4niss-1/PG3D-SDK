//Type is in global namespace

public class ClanServiceMessageItem : AbstractMessageItem
{
	private bool 专丏三丈不丄丄一丌; //Field offset: 0x48
	[Header("Service Message obj")]
	public GameObject parentObject; //Field offset: 0x50
	public UISprite background; //Field offset: 0x58
	public UILabel executorNick; //Field offset: 0x60
	public UILabel targetNick; //Field offset: 0x68
	public UILabel messageLabel; //Field offset: 0x70
	public UILabel timeLabel; //Field offset: 0x78
	public UIWidget widget; //Field offset: 0x80
	[Header("Your message obj")]
	public GameObject yourFonSprite; //Field offset: 0x88
	public UILabel yourMessageLabel; //Field offset: 0x90
	public UILabel yourTimeLabel; //Field offset: 0x98
	public UISprite yourSmileSprite; //Field offset: 0xA0
	public UIWidget yourWidget; //Field offset: 0xA8
	[Header("Other message obj")]
	public GameObject otherFonSprite; //Field offset: 0xB0
	public UILabel otherMessageLabel; //Field offset: 0xB8
	public UILabel otherTimeLabel; //Field offset: 0xC0
	public UISprite otherSmileSprite; //Field offset: 0xC8
	public UIWidget otherWidget; //Field offset: 0xD0

	public ClanServiceMessageItem() { }

	private void Awake() { }

	public virtual void SetBackground(上万丅丂丘丈丅丂东 丌且丁丘丈丗丅丒丅) { }

	public virtual void SetFon(bool 专丗丆丈丏三丆丝丏) { }

	public void SetMyMessage() { }

	public void SetOtherMessage() { }

	public void SetServiceMessage() { }

	public virtual void SetWidth(int 业丙丕丒丈东万丙丘) { }

	private void Start() { }

	private void Update() { }

	private void 一丒万丏丌专丟上丂(bool 丟丁丈世丒丌上世丄) { }

	private void 七丑丗丝丑丂丏七丘(bool 丟丁丈世丒丌上世丄) { }

	private void 丄丘丞丐丁丝丛三且(bool 丟丁丈世丒丌上世丄) { }

}
