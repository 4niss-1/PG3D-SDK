namespace UnityEngine.Localization.Tables;

[DefaultMember("Item")]
public abstract class DetailedLocalizationTable`1 : LocalizationTable, IDictionary<long, TEntry>, ICollection<KeyValuePair<long, TEntry>>, IEnumerable<KeyValuePair<long, TEntry>>, IEnumerable, ISerializationCallbackReceiver
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c<TEntry> <>9; //Field offset: 0x0
		public static Func<KeyValuePair<long, TEntry>, TEntry> <>9__33_1; //Field offset: 0x0
		public static Func<TableEntryData, long> <>9__41_0; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal TEntry <CheckForMissingSharedTableDataEntries>b__33_1(KeyValuePair<long, TEntry> e) { }

		internal long <OnAfterDeserialize>b__41_0(TableEntryData o) { }

	}

	private Dictionary<long, TEntry> m_TableEntries; //Field offset: 0x0

	public int Count
	{
		 get { } //Length: 42
	}

	public bool IsReadOnly
	{
		 get { } //Length: 3
	}

	public TEntry Item
	{
		 get { } //Length: 42
		 set { } //Length: 379
	}

	public TEntry Item
	{
		 get { } //Length: 72
		 set { } //Length: 257
	}

	private ICollection<long> System.Collections.Generic.IDictionary<System.Int64,TEntry>.Keys
	{
		 get { } //Length: 42
	}

	public ICollection<TEntry> Values
	{
		 get { } //Length: 42
	}

	protected DetailedLocalizationTable`1() { }

	[CompilerGenerated]
	private bool <CheckForMissingSharedTableDataEntries>b__33_0(KeyValuePair<long, TEntry> e) { }

	public void Add(long keyId, TEntry value) { }

	public void Add(KeyValuePair<long, TEntry> item) { }

	public virtual TEntry AddEntry(long keyId, string localized) { }

	public TEntry AddEntry(string key, string localized) { }

	public TEntry AddEntryFromReference(TableEntryReference entryReference, string localized) { }

	public IList<TEntry> CheckForMissingSharedTableDataEntries(MissingEntryAction action = 0) { }

	public void Clear() { }

	public bool Contains(KeyValuePair<long, TEntry> item) { }

	public bool ContainsKey(long keyId) { }

	public bool ContainsValue(string localized) { }

	public void CopyTo(KeyValuePair<long, TEntry>[] array, int arrayIndex) { }

	public override void CreateEmpty(TableEntryReference entryReference) { }

	internal TEntry CreateTableEntry(TableEntryData data) { }

	public abstract TEntry CreateTableEntry() { }

	public int get_Count() { }

	public bool get_IsReadOnly() { }

	public TEntry get_Item(string keyName) { }

	public TEntry get_Item(long key) { }

	public ICollection<TEntry> get_Values() { }

	public virtual TEntry GetEntry(long keyId) { }

	public TEntry GetEntry(string key) { }

	public TEntry GetEntryFromReference(TableEntryReference entryReference) { }

	public IEnumerator<KeyValuePair<long, TEntry>> GetEnumerator() { }

	public void OnAfterDeserialize() { }

	public void OnBeforeSerialize() { }

	public bool Remove(long keyId) { }

	public bool Remove(KeyValuePair<long, TEntry> item) { }

	public virtual bool RemoveEntry(long keyId) { }

	public bool RemoveEntry(string key) { }

	public void set_Item(string keyName, TEntry value) { }

	public void set_Item(long key, TEntry value) { }

	private ICollection<long> System.Collections.Generic.IDictionary<System.Int64,TEntry>.get_Keys() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public override string ToString() { }

	public bool TryGetValue(long keyId, out TEntry value) { }

}
