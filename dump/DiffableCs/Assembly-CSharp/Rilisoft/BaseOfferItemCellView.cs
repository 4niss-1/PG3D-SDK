namespace Rilisoft;

public abstract class BaseOfferItemCellView : MonoBehaviour
{
	[SerializeField]
	[丟世世三下一七丆丄]
	private OfferItem _item; //Field offset: 0x20
	private Action<BaseOfferItemCellView> 三丐丟丒丄丝丒丝业; //Field offset: 0x28
	[CompilerGenerated]
	private bool <丟三且世与三丂不丏>k__BackingField; //Field offset: 0x30

	protected abstract ButtonHandler 七丟与丈丛东丐丒专
	{
		 get { } //Length: 0
	}

	public bool 与三丈丅丈丄丟丝丏
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public OfferItem 与上万丞丒专丟七丘
	{
		 get { } //Length: 5
	}

	protected BaseOfferItemCellView() { }

	protected override void Awake() { }

	[CompilerGenerated]
	public bool get_IsSelected() { }

	public OfferItem get_Item() { }

	private void OnClick() { }

	public override void Set(OfferItem 丂丛且丒且丈上不东, Action<BaseOfferItemCellView> 与且丑丛丛世丟一三) { }

	public override void SetSelected(bool 万不三万丈东丙丏丗) { }

	protected override void Update() { }

	[CompilerGenerated]
	protected void 丂下丏丛专丌七丛丗(bool 丒丂丐丘丂三丅丐丕) { }

	private void 业丈丛丂丛东丅丈丏(object 丈丌与东不丁丌丏东, EventArgs 世与丄不丕上世丄丆) { }

	protected abstract ButtonHandler 丝世丑丝丛七丐丙丛() { }

}
