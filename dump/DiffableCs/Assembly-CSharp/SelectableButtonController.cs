//Type is in global namespace

public class SelectableButtonController : MonoBehaviour
{
	[CompilerGenerated]
	private Action 丒专丟丅世丒丈业世; //Field offset: 0x20
	[CompilerGenerated]
	private Action 上专下下丏业专不万; //Field offset: 0x28
	internal Action 一丅一业上上不世丒; //Field offset: 0x30
	public WidgetLayout widgetLayout; //Field offset: 0x38
	public UIGrid grid; //Field offset: 0x40
	public GridLayout gridLayout; //Field offset: 0x48
	public ConstrainedLayout constrainedLayout; //Field offset: 0x50
	[HideInInspector]
	public SelectableButton selectedButton; //Field offset: 0x58
	public List<SelectableButton> allButtons; //Field offset: 0x60

	public event Action 上专下下丏业专不万
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public event Action 丒专丟丅世丒丈业世
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public SelectableButtonController() { }

	[CompilerGenerated]
	public void add_onReselect(Action 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	public void add_onSelect(Action 丁丗世下七丒丑丏丒) { }

	public virtual void AddNewButton(SelectableButton 丂与丄丙世丛丞丗丙) { }

	public virtual void ClearAllButtons() { }

	public virtual void ClearLayout() { }

	public virtual void DisableButton(SelectableButton 丄专一丝丁一三丁丌) { }

	public virtual void EnableButton(SelectableButton 且丘世丒丘丈丆丂丗) { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	[CompilerGenerated]
	public void remove_onReselect(Action 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	public void remove_onSelect(Action 丁丗世下七丒丑丏丒) { }

	public virtual bool SelectButton(SelectableButton 丁不丂丘丄丌丈丌丐) { }

	internal void 与丌丄东不丑业一世() { }

	internal void 丐丏丞丝三丟丗东丅(SelectableButton 丟丝丛上丑不丛丒业) { }

	internal void 专业丟丄丂一三丌丏() { }

}
