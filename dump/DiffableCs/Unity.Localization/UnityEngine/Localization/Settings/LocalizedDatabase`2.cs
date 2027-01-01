namespace UnityEngine.Localization.Settings;

public abstract class LocalizedDatabase`2 : IPreloadRequired, IReset, IDisposable
{
	public struct TableEntryResult
	{
		[CompilerGenerated]
		private readonly TEntry <Entry>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		private readonly TTable <Table>k__BackingField; //Field offset: 0x0

		public TEntry Entry
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 4
		}

		public TTable Table
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 5
		}

		internal TableEntryResult(TEntry entry, TTable table) { }

		[CompilerGenerated]
		[IsReadOnly]
		public TEntry get_Entry() { }

		[CompilerGenerated]
		[IsReadOnly]
		public TTable get_Table() { }

	}

	internal static readonly LocaleIdentifier k_SelectedLocaleId; //Field offset: 0x0
	[SerializeField]
	private TableReference m_DefaultTableReference; //Field offset: 0x0
	[SerializeReference]
	private ITableProvider m_CustomTableProvider; //Field offset: 0x0
	[SerializeReference]
	private ITablePostprocessor m_CustomTablePostprocessor; //Field offset: 0x0
	[SerializeField]
	private AsynchronousBehaviour m_AsynchronousBehaviour; //Field offset: 0x0
	[SerializeField]
	private bool m_UseFallback; //Field offset: 0x0
	internal AsyncOperationHandle m_PreloadOperationHandle; //Field offset: 0x0
	private Action<AsyncOperationHandle> m_ReleaseNextFrame; //Field offset: 0x0
	private readonly Action<AsyncOperationHandle<TTable>> m_PatchTableContentsAction; //Field offset: 0x0
	private readonly Action<AsyncOperationHandle<TTable>> m_RegisterSharedTableAndGuidOperationAction; //Field offset: 0x0
	private readonly Action<AsyncOperationHandle<TTable>> m_RegisterCompletedTableOperationAction; //Field offset: 0x0
	[CompilerGenerated]
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"localeIdentifier", "tableNameOrGuid"})]
	private readonly Dictionary<ValueTuple<LocaleIdentifier, string>, AsyncOperationHandle<TTable>> <TableOperations>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly Dictionary<Guid, AsyncOperationHandle<SharedTableData>> <SharedTableDataOperations>k__BackingField; //Field offset: 0x0

	public AsynchronousBehaviour AsynchronousBehaviour
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public virtual TableReference DefaultTable
	{
		 get { } //Length: 19
		 set { } //Length: 26
	}

	public AsyncOperationHandle PreloadOperation
	{
		 get { } //Length: 417
	}

	internal Action<AsyncOperationHandle> ReleaseNextFrame
	{
		 get { } //Length: 5
	}

	internal Dictionary<Guid, AsyncOperationHandle<SharedTableData>> SharedTableDataOperations
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"localeIdentifier", "tableNameOrGuid"})]
	internal Dictionary<ValueTuple<LocaleIdentifier, string>, AsyncOperationHandle<TTable>> TableOperations
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ITablePostprocessor TablePostprocessor
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public ITableProvider TableProvider
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public bool UseFallback
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	private static LocalizedDatabase`2() { }

	public LocalizedDatabase`2() { }

	internal virtual LoadTableOperation<TTable, TEntry> CreateLoadTableOperation() { }

	internal virtual PreloadTablesOperation<TTable, TEntry> CreatePreloadTablesOperation() { }

	public AsynchronousBehaviour get_AsynchronousBehaviour() { }

	public virtual TableReference get_DefaultTable() { }

	public AsyncOperationHandle get_PreloadOperation() { }

	internal Action<AsyncOperationHandle> get_ReleaseNextFrame() { }

	[CompilerGenerated]
	internal Dictionary<Guid, AsyncOperationHandle<SharedTableData>> get_SharedTableDataOperations() { }

	[CompilerGenerated]
	internal Dictionary<ValueTuple<LocaleIdentifier, string>, AsyncOperationHandle<TTable>> get_TableOperations() { }

	public ITablePostprocessor get_TablePostprocessor() { }

	public ITableProvider get_TableProvider() { }

	public bool get_UseFallback() { }

	public virtual AsyncOperationHandle<IList<TTable>> GetAllTables(Locale locale = null) { }

	internal TableReference GetDefaultTable() { }

	public AsyncOperationHandle<TTable> GetDefaultTableAsync() { }

	internal AsyncOperationHandle<SharedTableData> GetSharedTableData(Guid tableNameGuid) { }

	public virtual TTable GetTable(TableReference tableReference, Locale locale = null) { }

	public virtual AsyncOperationHandle<TTable> GetTableAsync(TableReference tableReference, Locale locale = null) { }

	public virtual TableEntryResult<TTable, TEntry> GetTableEntry(TableReference tableReference, TableEntryReference tableEntryReference, Locale locale = null, FallbackBehavior fallbackBehavior = 0) { }

	public virtual AsyncOperationHandle<TableEntryResult<TTable, TEntry>> GetTableEntryAsync(TableReference tableReference, TableEntryReference tableEntryReference, Locale locale = null, FallbackBehavior fallbackBehavior = 0) { }

	public virtual bool IsTableLoaded(TableReference tableReference, Locale locale = null) { }

	public virtual void OnLocaleChanged(Locale locale) { }

	private void PatchTableContents(AsyncOperationHandle<TTable> tableOperation) { }

	public AsyncOperationHandle PreloadTables(TableReference tableReference, Locale locale = null) { }

	public AsyncOperationHandle PreloadTables(IList<TableReference> tableReferences, Locale locale = null) { }

	internal void RegisterCompletedTableOperation(AsyncOperationHandle<TTable> tableOperation) { }

	private void RegisterSharedTableAndGuidOperation(AsyncOperationHandle<TTable> tableOperation) { }

	private void RegisterTableNameOperation(AsyncOperationHandle<TTable> tableOperation, LocaleIdentifier localeIdentifier, string tableName) { }

	public void ReleaseAllTables(Locale locale = null) { }

	public void ReleaseTable(TableReference tableReference, Locale locale = null) { }

	internal virtual void ReleaseTableContents(TTable table) { }

	public void ResetState() { }

	public void set_AsynchronousBehaviour(AsynchronousBehaviour value) { }

	public virtual void set_DefaultTable(TableReference value) { }

	public void set_TablePostprocessor(ITablePostprocessor value) { }

	public void set_TableProvider(ITableProvider value) { }

	public void set_UseFallback(bool value) { }

	private void System.IDisposable.Dispose() { }

}
