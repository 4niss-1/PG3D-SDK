namespace Rilisoft;

public class ScrollOfferItemCellView : BaseOfferItemCellView
{
	[SerializeField]
	private UILabel _nameLabel; //Field offset: 0x38
	[SerializeField]
	private UILabel _partsCountLabel; //Field offset: 0x40
	[SerializeField]
	private GameObject _partsIndicator; //Field offset: 0x48
	[SerializeField]
	private GameObject[] _showIfSelected; //Field offset: 0x50
	[SerializeField]
	private UIBasicSprite _texture; //Field offset: 0x58

	protected virtual ButtonHandler 七丟与丈丛东丐丒专
	{
		 get { } //Length: 171
	}

	private UIBasicSprite 世丕丁七丞丑丗丐丒
	{
		private get { } //Length: 107
	}

	public ScrollOfferItemCellView() { }

	public virtual void Set(OfferItem 丂丛且丒且丈上不东, Action<BaseOfferItemCellView> 与且丑丛丛世丟一三) { }

	public virtual void SetSelected(bool 万不三万丈东丙丏丗) { }

	private UIBasicSprite 下专丆丙丟丑丈丁且() { }

	protected virtual ButtonHandler 丝世丑丝丛七丐丙丛() { }

}
