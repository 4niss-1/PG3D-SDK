namespace PGCompany;

internal class InventoryItemInfo : MonoBehaviour, 丄丅三丁丆丐专一丌<下丅上丐丆丁丄丒丗>
{
	[SerializeField]
	protected UIBasicSprite _texture; //Field offset: 0x20
	[SerializeField]
	protected List<UILabel> _nameLabels; //Field offset: 0x28
	[SerializeField]
	protected List<UILabel> _descriptionLabels; //Field offset: 0x30
	[SerializeField]
	protected GameObject _countContainer; //Field offset: 0x38
	[SerializeField]
	protected List<UILabel> _itemCountLabels; //Field offset: 0x40
	[CompilerGenerated]
	private 下丅上丐丆丁丄丒丗 <世丐丗丁丛一下丝上>k__BackingField; //Field offset: 0x48

	public 下丅上丐丆丁丄丒丗 丄一万三不东丒丂东
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public InventoryItemInfo() { }

	[CompilerGenerated]
	public 下丅上丐丆丁丄丒丗 get_Context() { }

	public virtual void SetCount(string 丄七丏丝万万丈三且) { }

	public virtual void SetDescription(string 丄七丏丝万万丈三且) { }

	public virtual void SetName(string 丄七丏丝万万丈三且) { }

	public virtual void SetTexture(Texture 丁丘丛丘万东丝丙丏) { }

	public virtual void Setup(下丅上丐丆丁丄丒丗 丒专丐不丌丄丙丆丂) { }

	protected virtual void UpdateView() { }

	[CompilerGenerated]
	private void 丞丕万下丅丘丐一东(下丅上丐丆丁丄丒丗 丁丗世下七丒丑丏丒) { }

}
