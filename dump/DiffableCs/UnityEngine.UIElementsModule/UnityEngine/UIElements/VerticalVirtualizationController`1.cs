namespace UnityEngine.UIElements;

internal abstract class VerticalVirtualizationController`1 : CollectionVirtualizationController
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c<T> <>9; //Field offset: 0x0
		public static Func<T> <>9__35_0; //Field offset: 0x0
		public static Action<T> <>9__35_1; //Field offset: 0x0
		public static Action<T> <>9__35_2; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal T <.ctor>b__35_0() { }

		internal void <.ctor>b__35_1(T i) { }

		internal void <.ctor>b__35_2(T i) { }

	}

	private readonly ObjectPool<T> m_Pool; //Field offset: 0x0
	protected BaseVerticalCollectionView m_CollectionView; //Field offset: 0x0
	protected List<T> m_ActiveItems; //Field offset: 0x0
	protected T m_DraggedItem; //Field offset: 0x0
	private Nullable<int> m_DeferredScrollToItemIndex; //Field offset: 0x0
	private readonly Action m_PerformDeferredScrollToItem; //Field offset: 0x0
	private IVisualElementScheduledItem m_ScheduleDeferredScrollToItem; //Field offset: 0x0
	private IVisualElementScheduledItem m_ScrollScheduledItem; //Field offset: 0x0
	private Action m_ScrollCallback; //Field offset: 0x0
	private int m_LastFocusedElementIndex; //Field offset: 0x0
	private List<int> m_LastFocusedElementTreeChildIndexes; //Field offset: 0x0
	protected readonly Func<T, bool> m_VisibleItemPredicateDelegate; //Field offset: 0x0
	protected List<T> m_ScrollInsertionList; //Field offset: 0x0
	private VisualElement m_EmptyRows; //Field offset: 0x0

	public override IEnumerable<ReusableCollectionItem> activeItems
	{
		 get { } //Length: 5
	}

	protected virtual bool alwaysRebindOnRefresh
	{
		 get { } //Length: 3
	}

	public override int firstVisibleIndex
	{
		 get { } //Length: 118
		protected set { } //Length: 38
	}

	internal T firstVisibleItem
	{
		 get { } //Length: 361
	}

	internal int itemsCount
	{
		 get { } //Length: 134
	}

	internal T lastVisibleItem
	{
		 get { } //Length: 149
	}

	protected SerializedVirtualizationData serializedData
	{
		 get { } //Length: 30
	}

	public override int visibleItemCount
	{
		 get { } //Length: 342
	}

	protected VerticalVirtualizationController`1(BaseVerticalCollectionView collectionView) { }

	internal override void EndDrag(int dropIndex) { }

	public override IEnumerable<ReusableCollectionItem> get_activeItems() { }

	protected virtual bool get_alwaysRebindOnRefresh() { }

	public override int get_firstVisibleIndex() { }

	internal T get_firstVisibleItem() { }

	internal int get_itemsCount() { }

	internal T get_lastVisibleItem() { }

	protected SerializedVirtualizationData get_serializedData() { }

	public override int get_visibleItemCount() { }

	protected int GetDraggedIndex() { }

	internal virtual T GetOrMakeItemAtIndex(int activeItemIndex = -1, int scrollViewIndex = -1) { }

	private void HandleFocus(ReusableCollectionItem recycledItem, int previousIndex) { }

	private bool IsContentContainerPanelDirtied() { }

	private void OnDestroyItem(ReusableCollectionItem item) { }

	private void OnDetachFromPanelEvent(DetachFromPanelEvent evt) { }

	public override void OnFocusIn(VisualElement leafTarget) { }

	public override void OnFocusOut(VisualElement willFocus) { }

	protected virtual void OnScrollUpdate() { }

	private void PerformDeferredScrollToItem() { }

	public override void Refresh(bool rebuild) { }

	internal virtual void ReleaseItem(int activeItemsIndex) { }

	protected void ScheduleDeferredScrollToItem() { }

	protected void ScheduleScroll() { }

	protected override void set_firstVisibleIndex(int value) { }

	protected void Setup(T recycledItem, int newIndex) { }

	protected bool ShouldDeferScrollToItem(int index) { }

	private bool ShouldStopDeferredScrollTo() { }

	internal override void StartDragItem(ReusableCollectionItem item) { }

	protected void StopDeferredScrollToItem() { }

	public override void UnbindAll() { }

	public override void UpdateBackground() { }

	protected virtual bool VisibleItemPredicate(T i) { }

}
