namespace Rilisoft;

public abstract class BaseOfferItemCellView : MonoBehaviour
{
	[SerializeField]
	[三且丅丄专丈且丂丂]
	private OfferItem _item; //Field offset: 0x20
	private Action<BaseOfferItemCellView> 业丁业丒专丄上丁东; //Field offset: 0x28
	[CompilerGenerated]
	private bool <丐丁丅丈丝丞下下与>k__BackingField; //Field offset: 0x30

	public bool 且丛丅与丘丒且丈业
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		protected set { } //Length: 4
	}

	protected abstract ButtonHandler 丙东与丑丝丐下丌业
	{
		 get { } //Length: 0
	}

	public OfferItem 东丁上世世上丄丘上
	{
		 get { } //Length: 5
	}

	protected BaseOfferItemCellView() { }

	protected virtual void Awake() { }

	[CompilerGenerated]
	public bool get_IsSelected() { }

	public OfferItem get_Item() { }

	private void OnClick() { }

	public virtual void Set(OfferItem 丂一丈七丈丂且丂丑, Action<BaseOfferItemCellView> 丒丞丑丐东丒丟丙丙) { }

	public virtual void SetSelected(bool 丆下一三世丈丞丆东) { }

	protected virtual void Update() { }

	private void 丈丈丗下丅丕丈丂下(object 丄世下七丄丏丟下丗, EventArgs 上丙丈下丆丞丕世丒) { }

	protected abstract ButtonHandler 丕丄丒丛丌丝丄与丙() { }

	[CompilerGenerated]
	protected void 丛丅丙丈丐丁丅丟且(bool 丁丗世下七丒丑丏丒) { }

}
