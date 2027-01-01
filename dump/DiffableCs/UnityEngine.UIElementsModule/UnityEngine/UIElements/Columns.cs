namespace UnityEngine.UIElements;

[DefaultMember("Item")]
[UxmlObject]
public class Columns : ICollection<Column>, IEnumerable<Column>, IEnumerable, INotifyBindablePropertyChanged
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Predicate<Column> <>9__87_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <UpdateVisibleColumns>b__87_0(Column c) { }

	}

	public enum StretchMode
	{
		Grow = 0,
		GrowAndFill = 1,
	}

	[Obsolete("UxmlObjectFactory is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	internal class UxmlObjectFactory
	{

		public UxmlObjectFactory() { }

	}

	[Obsolete("UxmlObjectFactory<T> is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	internal class UxmlObjectFactory`1
	{

		public UxmlObjectFactory`1() { }

	}

	[Obsolete("UxmlObjectTraits<T> is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	internal class UxmlObjectTraits`1
	{
		private readonly UxmlStringAttributeDescription m_PrimaryColumnName; //Field offset: 0x0
		private readonly UxmlEnumAttributeDescription<StretchMode> m_StretchMode; //Field offset: 0x0
		private readonly UxmlBoolAttributeDescription m_Reorderable; //Field offset: 0x0
		private readonly UxmlBoolAttributeDescription m_Resizable; //Field offset: 0x0
		private readonly UxmlBoolAttributeDescription m_ResizePreview; //Field offset: 0x0
		private readonly UxmlObjectListAttributeDescription<Column> m_Columns; //Field offset: 0x0

		public UxmlObjectTraits`1() { }

		public override void Init(ref T obj, IUxmlAttributes bag, CreationContext cc) { }

	}

	private static readonly BindingId primaryColumnNameProperty; //Field offset: 0x0
	private static readonly BindingId reorderableProperty; //Field offset: 0x98
	private static readonly BindingId resizableProperty; //Field offset: 0x130
	private static readonly BindingId resizePreviewProperty; //Field offset: 0x1C8
	private static readonly BindingId stretchModeProperty; //Field offset: 0x260
	private IList<Column> m_Columns; //Field offset: 0x10
	private List<Column> m_DisplayColumns; //Field offset: 0x18
	private List<Column> m_VisibleColumns; //Field offset: 0x20
	private bool m_VisibleColumnsDirty; //Field offset: 0x28
	private StretchMode m_StretchMode; //Field offset: 0x2C
	private bool m_Reorderable; //Field offset: 0x30
	private bool m_Resizable; //Field offset: 0x31
	private bool m_ResizePreview; //Field offset: 0x32
	private string m_PrimaryColumnName; //Field offset: 0x38
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private EventHandler<BindablePropertyChangedEventArgs> propertyChanged; //Field offset: 0x40
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private Action<ColumnsDataType> changed; //Field offset: 0x48
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private Action<Column, int> columnAdded; //Field offset: 0x50
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private Action<Column> columnRemoved; //Field offset: 0x58
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private Action<Column, ColumnDataType> columnChanged; //Field offset: 0x60
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private Action<Column> columnResized; //Field offset: 0x68
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private Action<Column, int, int> columnReordered; //Field offset: 0x70

	internal event Action<ColumnsDataType> changed
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	internal event Action<Column, int> columnAdded
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	internal event Action<Column, ColumnDataType> columnChanged
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	internal event Action<Column> columnRemoved
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	internal event Action<Column, int, int> columnReordered
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	internal event Action<Column> columnResized
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public event EventHandler<BindablePropertyChangedEventArgs> propertyChanged
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public int Count
	{
		 get { } //Length: 70
	}

	internal IEnumerable<Column> displayList
	{
		 get { } //Length: 26
	}

	public bool IsReadOnly
	{
		 get { } //Length: 73
	}

	public Column Item
	{
		 get { } //Length: 84
	}

	public Column Item
	{
		 get { } //Length: 373
	}

	[CreateProperty]
	public string primaryColumnName
	{
		 get { } //Length: 5
		 set { } //Length: 164
	}

	[CreateProperty]
	public bool reorderable
	{
		 get { } //Length: 5
		 set { } //Length: 149
	}

	[CreateProperty]
	public bool resizable
	{
		 get { } //Length: 5
		 set { } //Length: 149
	}

	[CreateProperty]
	public bool resizePreview
	{
		 get { } //Length: 5
		 set { } //Length: 149
	}

	[CreateProperty]
	public StretchMode stretchMode
	{
		 get { } //Length: 4
		 set { } //Length: 146
	}

	internal IEnumerable<Column> visibleList
	{
		 get { } //Length: 26
	}

	private static Columns() { }

	public Columns() { }

	public void Add(Column item) { }

	[CompilerGenerated]
	internal void add_changed(Action<ColumnsDataType> value) { }

	[CompilerGenerated]
	internal void add_columnAdded(Action<Column, int> value) { }

	[CompilerGenerated]
	internal void add_columnChanged(Action<Column, ColumnDataType> value) { }

	[CompilerGenerated]
	internal void add_columnRemoved(Action<Column> value) { }

	[CompilerGenerated]
	internal void add_columnReordered(Action<Column, int, int> value) { }

	[CompilerGenerated]
	internal void add_columnResized(Action<Column> value) { }

	[CompilerGenerated]
	public void add_propertyChanged(EventHandler<BindablePropertyChangedEventArgs> value) { }

	public void Clear() { }

	public bool Contains(string name) { }

	public bool Contains(Column item) { }

	public void CopyTo(Column[] array, int arrayIndex) { }

	private void DirtyVisibleColumns() { }

	public int get_Count() { }

	internal IEnumerable<Column> get_displayList() { }

	public bool get_IsReadOnly() { }

	public Column get_Item(int index) { }

	public Column get_Item(string name) { }

	public string get_primaryColumnName() { }

	public bool get_reorderable() { }

	public bool get_resizable() { }

	public bool get_resizePreview() { }

	public StretchMode get_stretchMode() { }

	internal IEnumerable<Column> get_visibleList() { }

	public IEnumerator<Column> GetEnumerator() { }

	public int IndexOf(Column column) { }

	private void InitOrderColumns() { }

	public void Insert(int index, Column column) { }

	public bool IsPrimary(Column column) { }

	private void NotifyChange(ColumnsDataType type) { }

	private void NotifyPropertyChanged(in BindingId property) { }

	private void OnColumnChanged(Column column, ColumnDataType type) { }

	private void OnColumnResized(Column column) { }

	private void OnColumnsPropertyChanged(object sender, BindablePropertyChangedEventArgs args) { }

	public bool Remove(Column column) { }

	[CompilerGenerated]
	internal void remove_changed(Action<ColumnsDataType> value) { }

	[CompilerGenerated]
	internal void remove_columnAdded(Action<Column, int> value) { }

	[CompilerGenerated]
	internal void remove_columnChanged(Action<Column, ColumnDataType> value) { }

	[CompilerGenerated]
	internal void remove_columnRemoved(Action<Column> value) { }

	[CompilerGenerated]
	internal void remove_columnReordered(Action<Column, int, int> value) { }

	[CompilerGenerated]
	internal void remove_columnResized(Action<Column> value) { }

	[CompilerGenerated]
	public void remove_propertyChanged(EventHandler<BindablePropertyChangedEventArgs> value) { }

	public void ReorderDisplay(int from, int to) { }

	public void set_primaryColumnName(string value) { }

	public void set_reorderable(bool value) { }

	public void set_resizable(bool value) { }

	public void set_resizePreview(bool value) { }

	public void set_stretchMode(StretchMode value) { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	private void UpdateVisibleColumns() { }

}
