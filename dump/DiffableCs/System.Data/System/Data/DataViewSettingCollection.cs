namespace System.Data;

[DefaultMember("Item")]
public class DataViewSettingCollection : ICollection, IEnumerable
{
	private sealed class DataViewSettingsEnumerator : IEnumerator
	{
		private DataViewSettingCollection _dataViewSettings; //Field offset: 0x10
		private IEnumerator _tableEnumerator; //Field offset: 0x18

		public object Current
		{
			 get { } //Length: 190
		}

		public DataViewSettingsEnumerator(DataViewManager dvm) { }

		public object get_Current() { }

		public bool MoveNext() { }

		public void Reset() { }

	}

	private readonly DataViewManager _dataViewManager; //Field offset: 0x10
	private readonly Hashtable _list; //Field offset: 0x18

	[Browsable(False)]
	public virtual int Count
	{
		 get { } //Length: 65
	}

	[Browsable(False)]
	public bool IsSynchronized
	{
		 get { } //Length: 3
	}

	public virtual DataViewSetting Item
	{
		 get { } //Length: 353
		 set { } //Length: 187
	}

	[Browsable(False)]
	public object SyncRoot
	{
		 get { } //Length: 4
	}

	internal DataViewSettingCollection(DataViewManager dataViewManager) { }

	public void CopyTo(Array ar, int index) { }

	public virtual int get_Count() { }

	public bool get_IsSynchronized() { }

	public virtual DataViewSetting get_Item(DataTable table) { }

	public object get_SyncRoot() { }

	public IEnumerator GetEnumerator() { }

	internal void Remove(DataTable table) { }

	public virtual void set_Item(DataTable table, DataViewSetting value) { }

}
