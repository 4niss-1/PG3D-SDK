namespace UnityEngine.UIElements;

public abstract class BaseTreeView : BaseVerticalCollectionView
{
	[Obsolete("UxmlTraits is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	public class UxmlTraits : UxmlTraits
	{
		private readonly UxmlBoolAttributeDescription m_AutoExpand; //Field offset: 0xC8

		public UxmlTraits() { }

		public override void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc) { }

	}

	internal static readonly BindingId autoExpandProperty; //Field offset: 0x0
	internal static CustomStyleProperty<float> s_TreeViewIndentProperty; //Field offset: 0x98
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal static readonly int invalidId; //Field offset: 0xA0
	public static readonly string ussClassName; //Field offset: 0xA8
	public static readonly string itemUssClassName; //Field offset: 0xB0
	public static readonly string itemToggleUssClassName; //Field offset: 0xB8
	[Obsolete("Individual item indents are no longer used, see itemIndentUssClassName instead", False)]
	public static readonly string itemIndentsContainerUssClassName; //Field offset: 0xC0
	public static readonly string itemIndentUssClassName; //Field offset: 0xC8
	public static readonly string itemContentContainerUssClassName; //Field offset: 0xD0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private Action<TreeViewExpansionChangedArgs> itemExpandedChanged; //Field offset: 0x3C8
	private bool m_AutoExpand; //Field offset: 0x3D0
	[DontCreateProperty]
	[SerializeField]
	private List<int> m_ExpandedItemIds; //Field offset: 0x3D8
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private Nullable<float> <customIdent>k__BackingField; //Field offset: 0x3E0

	[CreateProperty]
	public bool autoExpand
	{
		 get { } //Length: 8
		 set { } //Length: 130
	}

	internal Nullable<float> customIdent
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	internal List<int> expandedItemIds
	{
		 get { } //Length: 8
		 set { } //Length: 19
	}

	[CreateProperty(ReadOnly = True)]
	public IList itemsSource
	{
		 get { } //Length: 48
		internal set { } //Length: 121
	}

	public BaseTreeViewController viewController
	{
		 get { } //Length: 117
	}

	private static BaseTreeView() { }

	public BaseTreeView(int itemHeight) { }

	public BaseTreeView() { }

	[CompilerGenerated]
	private int <SetSelectionInternalById>b__60_0(int id) { }

	public void CollapseItem(int id, bool collapseAllChildren = false, bool refresh = true) { }

	private void CollapseItemByIndex(int index, bool collapseAll) { }

	internal override ICollectionDragAndDropController CreateDragAndDropController() { }

	private protected override void CreateVirtualizationController() { }

	public void ExpandItem(int id, bool expandAllChildren = false, bool refresh = true) { }

	private void ExpandItemByIndex(int index, bool expandAll) { }

	public bool get_autoExpand() { }

	[CompilerGenerated]
	internal Nullable<float> get_customIdent() { }

	internal List<int> get_expandedItemIds() { }

	public IList get_itemsSource() { }

	public BaseTreeViewController get_viewController() { }

	private int GetItemIndex(int id, bool expand = false) { }

	private protected override bool HandleItemNavigation(bool moveIn, bool altPressed) { }

	public bool IsExpanded(int id) { }

	private bool IsExpandedByIndex(int index) { }

	private void OnCustomStyleResolved(CustomStyleResolvedEvent evt) { }

	private void OnItemExpandedChanged(TreeViewExpansionChangedArgs arg) { }

	private void OnItemIndexChanged(int srcIndex, int dstIndex) { }

	internal override void OnViewDataReady() { }

	public void set_autoExpand(bool value) { }

	[CompilerGenerated]
	private void set_customIdent(Nullable<float> value) { }

	internal void set_expandedItemIds(List<int> value) { }

	internal void set_itemsSource(IList value) { }

	public void SetSelectionById(IEnumerable<int> ids) { }

	public void SetSelectionById(int id) { }

	internal void SetSelectionInternalById(IEnumerable<int> ids, bool sendNotification) { }

	public override void SetViewController(CollectionViewController controller) { }

}
