namespace UnityEngine.UIElements;

internal class ReusableListViewItem : ReusableCollectionItem
{
	private static readonly string k_SortingDisablesReorderingTooltip; //Field offset: 0x0
	private VisualElement m_Container; //Field offset: 0x48
	private VisualElement m_DragHandle; //Field offset: 0x50
	private VisualElement m_ItemContainer; //Field offset: 0x58

	public override VisualElement rootElement
	{
		 get { } //Length: 14
	}

	private static ReusableListViewItem() { }

	public ReusableListViewItem() { }

	public override void DetachElement() { }

	public override VisualElement get_rootElement() { }

	public void Init(VisualElement item, bool usesAnimatedDragger) { }

	protected override void OnGeometryChanged(GeometryChangedEvent evt) { }

	public override void PreAttachElement() { }

	public override void SetDragGhost(bool dragGhost) { }

	public void SetDragHandleEnabled(bool enabled) { }

	public void UpdateDragHandle(bool needsDragHandle) { }

	protected void UpdateHierarchy(VisualElement root, VisualElement item, bool usesAnimatedDragger) { }

}
