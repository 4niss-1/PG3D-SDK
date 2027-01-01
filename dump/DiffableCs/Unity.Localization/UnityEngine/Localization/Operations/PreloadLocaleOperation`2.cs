namespace UnityEngine.Localization.Operations;

internal class PreloadLocaleOperation`2
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c<TTable, TEntry> <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal PreloadLocaleOperation<TTable, TEntry> <.cctor>b__28_0() { }

	}

	public static readonly ObjectPool<PreloadLocaleOperation<TTable, TEntry>> Pool; //Field offset: 0x0
	private readonly Action<AsyncOperationHandle<IList<IResourceLocation>>> m_LoadTablesAction; //Field offset: 0x0
	private readonly Action<AsyncOperationHandle<TTable>> m_LoadTableContentsAction; //Field offset: 0x0
	private readonly Action<AsyncOperationHandle> m_FinishPreloadingAction; //Field offset: 0x0
	private readonly Action<AsyncOperationHandle<IList<AsyncOperationHandle>>> m_PreloadTablesCompletedAction; //Field offset: 0x0
	private LocalizedDatabase<TTable, TEntry> m_Database; //Field offset: 0x0
	private Locale m_Locale; //Field offset: 0x0
	private AsyncOperationHandle<IList<IResourceLocation>> m_LoadResourcesOperation; //Field offset: 0x0
	private AsyncOperationHandle<IList<AsyncOperationHandle>> m_LoadTablesGroupOperation; //Field offset: 0x0
	private AsyncOperationHandle<IList<AsyncOperationHandle>> m_LoadTableContentsOperation; //Field offset: 0x0
	private readonly List<AsyncOperationHandle> m_LoadTablesOperations; //Field offset: 0x0
	private readonly List<AsyncOperationHandle> m_PreloadTableContentsOperations; //Field offset: 0x0
	private readonly List<string> m_ResourceLabels; //Field offset: 0x0
	private float m_Progress; //Field offset: 0x0

	protected override string DebugName
	{
		 get { } //Length: 103
	}

	protected override float Progress
	{
		 get { } //Length: 9
	}

	private static PreloadLocaleOperation`2() { }

	public PreloadLocaleOperation`2() { }

	private void BeginPreloading() { }

	private void CompleteAndRelease(bool success, string errorMsg) { }

	protected override void Destroy() { }

	protected override void Execute() { }

	private void FinishPreloading(AsyncOperationHandle op) { }

	protected override string get_DebugName() { }

	protected override float get_Progress() { }

	public void Init(LocalizedDatabase<TTable, TEntry> database, Locale locale) { }

	private void LoadTableContents(AsyncOperationHandle<TTable> operation) { }

	private void LoadTables(AsyncOperationHandle<IList<IResourceLocation>> loadResourcesOperation) { }

	private void PreloadTablesCompleted(AsyncOperationHandle<IList<AsyncOperationHandle>> obj) { }

}
