namespace UnityEngine.UIElements;

internal class FixedHeightVirtualizationController`1
{
	private Nullable<int> m_ScrolledToItemIndex; //Field offset: 0x0
	private bool m_ForcedScroll; //Field offset: 0x0

	private float resolvedItemHeight
	{
		 get { } //Length: 38
	}

	public FixedHeightVirtualizationController`1(BaseVerticalCollectionView collectionView) { }

	internal override void EndDrag(int dropIndex) { }

	private float get_resolvedItemHeight() { }

	public override float GetExpectedContentHeight() { }

	public override float GetExpectedItemHeight(int index) { }

	public override int GetIndexFromPosition(Vector2 position) { }

	internal override T GetOrMakeItemAtIndex(int activeItemIndex = -1, int scrollViewIndex = -1) { }

	private void OnGeometryChangedEvent(GeometryChangedEvent evt) { }

	public override void OnScroll(Vector2 scrollOffset) { }

	protected override void OnScrollUpdate() { }

	public override void Resize(Vector2 size) { }

	public override void ScrollToItem(int index) { }

	protected override bool VisibleItemPredicate(T i) { }

}
