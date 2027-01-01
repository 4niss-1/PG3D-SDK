namespace UnityEngine.Localization.Operations;

internal class LoadTableOperation`2
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c<TTable, TEntry> <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal LoadTableOperation<TTable, TEntry> <.cctor>b__26_0() { }

	}

	public static readonly ObjectPool<LoadTableOperation<TTable, TEntry>> Pool; //Field offset: 0x0
	private readonly Action<AsyncOperationHandle<SharedTableData>> m_LoadTableByGuidAction; //Field offset: 0x0
	private readonly Action<AsyncOperationHandle<IList<IResourceLocation>>> m_LoadTableResourceAction; //Field offset: 0x0
	private readonly Action<AsyncOperationHandle<TTable>> m_TableLoadedAction; //Field offset: 0x0
	private readonly Action<AsyncOperationHandle<TTable>> m_CustomTableLoadedAction; //Field offset: 0x0
	private LocalizedDatabase<TTable, TEntry> m_Database; //Field offset: 0x0
	private TableReference m_TableReference; //Field offset: 0x0
	private AsyncOperationHandle<TTable> m_LoadTableOperation; //Field offset: 0x0
	private Locale m_SelectedLocale; //Field offset: 0x0
	private string m_CollectionName; //Field offset: 0x0
	[CompilerGenerated]
	private Action<AsyncOperationHandle<TTable>> <RegisterTableOperation>k__BackingField; //Field offset: 0x0

	public Action<AsyncOperationHandle<TTable>> RegisterTableOperation
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	private static LoadTableOperation`2() { }

	public LoadTableOperation`2() { }

	private void CustomTableLoaded(AsyncOperationHandle<TTable> operationHandle) { }

	private void DefaultLoadTableByName() { }

	protected override void Destroy() { }

	protected override void Execute() { }

	private void FindTableByName(string collectionName) { }

	[CompilerGenerated]
	public Action<AsyncOperationHandle<TTable>> get_RegisterTableOperation() { }

	public void Init(LocalizedDatabase<TTable, TEntry> database, TableReference tableReference, Locale locale) { }

	private void LoadTableByGuid(AsyncOperationHandle<SharedTableData> operationHandle) { }

	private void LoadTableResource(AsyncOperationHandle<IList<IResourceLocation>> operationHandle) { }

	[CompilerGenerated]
	private void set_RegisterTableOperation(Action<AsyncOperationHandle<TTable>> value) { }

	private void TableLoaded(AsyncOperationHandle<TTable> operationHandle) { }

	public override string ToString() { }

	private bool TryLoadWithTableProvider() { }

}
