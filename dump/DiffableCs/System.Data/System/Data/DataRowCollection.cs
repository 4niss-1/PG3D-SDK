namespace System.Data;

[DefaultMember("Item")]
public sealed class DataRowCollection : InternalDataCollectionBase
{
	private sealed class DataRowTree
	{

		internal DataRowTree() { }

		protected override int CompareNode(DataRow record1, DataRow record2) { }

		protected override int CompareSateliteTreeNode(DataRow record1, DataRow record2) { }

	}

	private readonly DataTable _table; //Field offset: 0x10
	private readonly DataRowTree _list; //Field offset: 0x18
	internal int _nullInList; //Field offset: 0x20

	public override int Count
	{
		 get { } //Length: 68
	}

	public DataRow Item
	{
		 get { } //Length: 81
	}

	internal DataRowCollection(DataTable table) { }

	public void Add(DataRow row) { }

	internal DataRow AddWithColumnEvents(object[] values) { }

	internal void ArrayAdd(DataRow row) { }

	internal void ArrayClear() { }

	internal void ArrayInsert(DataRow row, int pos) { }

	internal void ArrayRemove(DataRow row) { }

	public override void CopyTo(Array ar, int index) { }

	public void CopyTo(DataRow[] array, int index) { }

	internal void DiffInsertAt(DataRow row, int pos) { }

	public override int get_Count() { }

	public DataRow get_Item(int index) { }

	public override IEnumerator GetEnumerator() { }

	public int IndexOf(DataRow row) { }

}
