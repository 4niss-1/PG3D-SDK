namespace UnityEngine.UIElements;

internal class ReusableTreeViewItem : ReusableCollectionItem
{
	private Toggle m_Toggle; //Field offset: 0x48
	private VisualElement m_Container; //Field offset: 0x50
	internal VisualElement m_IndentElement; //Field offset: 0x58
	private VisualElement m_BindableContainer; //Field offset: 0x60
	private VisualElement m_Checkmark; //Field offset: 0x68
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private Action<PointerUpEvent> onPointerUp; //Field offset: 0x70
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private Action<ChangeEvent<bool>> onToggleValueChanged; //Field offset: 0x78
	internal int m_Depth; //Field offset: 0x80
	private float m_IndentWidth; //Field offset: 0x84
	internal Nullable<float> customIndentWidth; //Field offset: 0x88
	private EventCallback<PointerUpEvent> m_PointerUpCallback; //Field offset: 0x90
	private EventCallback<ChangeEvent<bool>> m_ToggleValueChangedCallback; //Field offset: 0x98
	private EventCallback<GeometryChangedEvent> m_ToggleGeometryChangedCallback; //Field offset: 0xA0

	public event Action<PointerUpEvent> onPointerUp
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public event Action<ChangeEvent<bool>> onToggleValueChanged
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	internal float indentWidth
	{
		 get { } //Length: 91
	}

	public override VisualElement rootElement
	{
		 get { } //Length: 14
	}

	public ReusableTreeViewItem() { }

	[CompilerGenerated]
	public void add_onPointerUp(Action<PointerUpEvent> value) { }

	[CompilerGenerated]
	public void add_onToggleValueChanged(Action<ChangeEvent<bool>> value) { }

	public override void DetachElement() { }

	internal float get_indentWidth() { }

	public override VisualElement get_rootElement() { }

	public void Indent(int depth) { }

	public override void Init(VisualElement item) { }

	protected void InitExpandHierarchy(VisualElement root, VisualElement item) { }

	private void OnPointerUp(PointerUpEvent evt) { }

	private void OnToggleGeometryChanged(GeometryChangedEvent evt) { }

	private void OnToggleValueChanged(ChangeEvent<bool> evt) { }

	public override void PreAttachElement() { }

	[CompilerGenerated]
	public void remove_onPointerUp(Action<PointerUpEvent> value) { }

	[CompilerGenerated]
	public void remove_onToggleValueChanged(Action<ChangeEvent<bool>> value) { }

	public void SetExpandedWithoutNotify(bool expanded) { }

	public void SetToggleVisibility(bool visible) { }

	private void UpdateIndentLayout() { }

}
