namespace UnityEngine.UIElements;

public abstract class BaseTreeViewController : CollectionViewController
{
	[CompilerGenerated]
	private sealed class <GetAllItemIds>d__23 : IEnumerable<int>, IEnumerable, IEnumerator<int>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private int <>2__current; //Field offset: 0x14
		private int <>l__initialThreadId; //Field offset: 0x18
		private IEnumerable<int> rootIds; //Field offset: 0x20
		public IEnumerable<int> <>3__rootIds; //Field offset: 0x28
		public BaseTreeViewController <>4__this; //Field offset: 0x30
		private Enumerator <>s__1; //Field offset: 0x38
		private HierarchyFlattenedNode <flattenedNode>5__2; //Field offset: 0x58
		private HierarchyNode <node>5__3; //Field offset: 0x7C
		private IEnumerator<int> <>s__4; //Field offset: 0x88
		private int <id>5__5; //Field offset: 0x90
		private HierarchyNode <parentNode>5__6; //Field offset: 0x94
		private HierarchyFlattenedChildrenEnumerable <flattenedNodeChildren>5__7; //Field offset: 0xA0
		private Enumerator <>s__8; //Field offset: 0xD0
		private HierarchyFlattenedNode <flattenedNode>5__9; //Field offset: 0x110

		private int System.Collections.Generic.IEnumerator<System.Int32>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 4
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 33
		}

		[DebuggerHidden]
		public <GetAllItemIds>d__23(int <>1__state) { }

		private void <>m__Finally1() { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<int> System.Collections.Generic.IEnumerable<System.Int32>.GetEnumerator() { }

		[DebuggerHidden]
		private int System.Collections.Generic.IEnumerator<System.Int32>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <GetChildrenIds>d__25 : IEnumerable<int>, IEnumerable, IEnumerator<int>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private int <>2__current; //Field offset: 0x14
		private int <>l__initialThreadId; //Field offset: 0x18
		private int id; //Field offset: 0x1C
		public int <>3__id; //Field offset: 0x20
		public BaseTreeViewController <>4__this; //Field offset: 0x28
		private HierarchyNode <nodeById>5__1; //Field offset: 0x30
		private HierarchyNodeChildren <nodes>5__2; //Field offset: 0x38
		private Enumerator <>s__3; //Field offset: 0x50
		private HierarchyNode <node>5__4; //Field offset: 0x70

		private int System.Collections.Generic.IEnumerator<System.Int32>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 4
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 33
		}

		[DebuggerHidden]
		public <GetChildrenIds>d__25(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<int> System.Collections.Generic.IEnumerable<System.Int32>.GetEnumerator() { }

		[DebuggerHidden]
		private int System.Collections.Generic.IEnumerator<System.Int32>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <GetChildrenIdsByIndex>d__41 : IEnumerable<int>, IEnumerable, IEnumerator<int>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private int <>2__current; //Field offset: 0x14
		private int <>l__initialThreadId; //Field offset: 0x18
		private int index; //Field offset: 0x1C
		public int <>3__index; //Field offset: 0x20
		public BaseTreeViewController <>4__this; //Field offset: 0x28
		private HierarchyNodeChildren <nodes>5__1; //Field offset: 0x30
		private Enumerator <>s__2; //Field offset: 0x48
		private HierarchyNode <node>5__3; //Field offset: 0x68

		private int System.Collections.Generic.IEnumerator<System.Int32>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 4
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 33
		}

		[DebuggerHidden]
		public <GetChildrenIdsByIndex>d__41(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<int> System.Collections.Generic.IEnumerable<System.Int32>.GetEnumerator() { }

		[DebuggerHidden]
		private int System.Collections.Generic.IEnumerator<System.Int32>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	private static readonly ProfilerMarker K_ExpandItemByIndex; //Field offset: 0x0
	private protected Hierarchy m_Hierarchy; //Field offset: 0x30
	private protected HierarchyFlattened m_HierarchyFlattened; //Field offset: 0x38
	private protected HierarchyViewModel m_HierarchyViewModel; //Field offset: 0x40
	private protected Dictionary<int, HierarchyNode> m_IdToNodeDictionary; //Field offset: 0x48
	private IHierarchyProperty<int> m_TreeViewDataProperty; //Field offset: 0x50
	private bool m_HierarchyHasPendingChanged; //Field offset: 0x58
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private Action<TreeViewExpansionChangedArgs> itemExpandedChanged; //Field offset: 0x60

	internal event Action<TreeViewExpansionChangedArgs> itemExpandedChanged
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	protected BaseTreeView baseTreeView
	{
		 get { } //Length: 114
	}

	private protected Hierarchy hierarchy
	{
		 get { } //Length: 5
		 set { } //Length: 352
	}

	public override IList itemsSource
	{
		 get { } //Length: 5
		 set { } //Length: 78
	}

	private static BaseTreeViewController() { }

	protected BaseTreeViewController() { }

	[CompilerGenerated]
	internal void add_itemExpandedChanged(Action<TreeViewExpansionChangedArgs> value) { }

	public virtual bool CanChangeExpandedState(int id) { }

	internal void ClearIdToNodeDictionary() { }

	public void CollapseItem(int id, bool collapseAllChildren, bool refresh = true) { }

	public void CollapseItemByIndex(int index, bool collapseAllChildren, bool refresh = true) { }

	private void CollapseItemByNode(in HierarchyNode node, bool collapseAllChildren, bool refresh) { }

	internal HierarchyNode CreateNode(in HierarchyNode parent) { }

	internal void DisposeHierarchy() { }

	public bool Exists(int id) { }

	public void ExpandItem(int id, bool expandAllChildren, bool refresh = true) { }

	public void ExpandItemByIndex(int index, bool expandAllChildren, bool refresh = true) { }

	private void ExpandItemByNode(in HierarchyNode node, bool expandAllChildren, bool refresh) { }

	protected override void Finalize() { }

	protected BaseTreeView get_baseTreeView() { }

	private protected Hierarchy get_hierarchy() { }

	public override IList get_itemsSource() { }

	[IteratorStateMachine(typeof(<GetAllItemIds>d__23))]
	public virtual IEnumerable<int> GetAllItemIds(IEnumerable<int> rootIds = null) { }

	public int GetChildIndexForId(int id) { }

	[IteratorStateMachine(typeof(<GetChildrenIds>d__25))]
	public virtual IEnumerable<int> GetChildrenIds(int id) { }

	[IteratorStateMachine(typeof(<GetChildrenIdsByIndex>d__41))]
	public IEnumerable<int> GetChildrenIdsByIndex(int index) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal void GetExpandedItemIds(List<int> list) { }

	internal HierarchyNode GetHierarchyNodeById(int id) { }

	internal HierarchyNode GetHierarchyNodeByIndex(int index) { }

	public override int GetIdForIndex(int index) { }

	public int GetIndentationDepth(int id) { }

	public int GetIndentationDepthByIndex(int index) { }

	public override int GetIndexForId(int id) { }

	public virtual int GetParentId(int id) { }

	public virtual bool HasChildren(int id) { }

	public bool HasChildrenByIndex(int index) { }

	internal override void InvokeBindItem(ReusableCollectionItem reusableItem, int index) { }

	internal override void InvokeDestroyItem(ReusableCollectionItem reusableItem) { }

	internal override void InvokeMakeItem(ReusableCollectionItem reusableItem) { }

	private bool IsChildOf(int childId, int id) { }

	public bool IsExpanded(int id) { }

	public bool IsExpandedByIndex(int index) { }

	private bool IsIndexValid(int index) { }

	internal bool IsViewDataKeyEnabled() { }

	public virtual void Move(int id, int newParentId, int childIndex = -1, bool rebuildTree = true) { }

	private void OnItemPointerUp(PointerUpEvent evt) { }

	private void OnToggleValueChanged(ChangeEvent<bool> evt) { }

	internal void OnViewDataReadyUpdateNodes() { }

	internal void PostInitRegistration(ReusableTreeViewItem treeItem) { }

	internal override void PreRefresh() { }

	private void RaiseItemExpandedChanged(int id, bool isExpanded, bool isAppliedToAllChildren) { }

	internal void RaiseItemParentChanged(int id, int newParentId) { }

	[CompilerGenerated]
	internal void remove_itemExpandedChanged(Action<TreeViewExpansionChangedArgs> value) { }

	private protected void set_hierarchy(Hierarchy value) { }

	public override void set_itemsSource(IList value) { }

	internal void UpdateHierarchy() { }

	internal void UpdateIdToNodeDictionary(int id, in HierarchyNode node, bool isAdd = true) { }

	internal void UpdateSortOrder(in HierarchyNode newParent, in HierarchyNode insertedNode, int insertedIndex) { }

}
