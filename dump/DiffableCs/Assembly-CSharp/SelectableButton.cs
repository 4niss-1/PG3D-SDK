//Type is in global namespace

public class SelectableButton : MonoBehaviour
{
	public SelectableButtonController selectableButtonController; //Field offset: 0x20
	[CompilerGenerated]
	private Action 丒专丟丅世丒丈业世; //Field offset: 0x28
	[HideInInspector]
	public bool selected; //Field offset: 0x30
	[SerializeField]
	protected GameObject selectedBG; //Field offset: 0x38
	[SerializeField]
	protected GameObject notSelectedBG; //Field offset: 0x40
	[SerializeField]
	protected GameObject disabledBG; //Field offset: 0x48
	[SerializeField]
	protected UIWidget sizeWidget; //Field offset: 0x50
	[SerializeField]
	protected List<UIRect> rectsToUpdate; //Field offset: 0x58
	[SerializeField]
	protected Vector2 notSelectedSize; //Field offset: 0x60
	[SerializeField]
	protected Vector2 selectedSize; //Field offset: 0x68
	public TriggerEvent customCallback; //Field offset: 0x70
	public bool canInteract; //Field offset: 0x78

	public event Action 丒专丟丅世丒丈业世
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public SelectableButton() { }

	[CompilerGenerated]
	public void add_onSelect(Action 丁丗世下七丒丑丏丒) { }

	public virtual void Disable() { }

	public virtual void Enable() { }

	public void InvokeCustomCallback() { }

	public virtual void OnClick() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	[CompilerGenerated]
	public void remove_onSelect(Action 丁丗世下七丒丑丏丒) { }

	public virtual void Reset() { }

	public virtual void Select(bool 上丏丁且业三世上七) { }

	public virtual void Toggle(bool 丁丒与丏七七丛下丝) { }

	public void U_OnClick() { }

	public virtual void UpdateSize() { }

}
