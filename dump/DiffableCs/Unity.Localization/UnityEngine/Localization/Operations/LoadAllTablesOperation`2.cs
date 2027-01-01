namespace UnityEngine.Localization.Operations;

internal class LoadAllTablesOperation`2
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c<TTable, TEntry> <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal LoadAllTablesOperation<TTable, TEntry> <.cctor>b__10_0() { }

	}

	public static readonly ObjectPool<LoadAllTablesOperation<TTable, TEntry>> Pool; //Field offset: 0x0
	private readonly Action<AsyncOperationHandle<IList<TTable>>> m_LoadingCompletedAction; //Field offset: 0x0
	private AsyncOperationHandle<IList<TTable>> m_AllTablesOperation; //Field offset: 0x0
	private LocalizedDatabase<TTable, TEntry> m_Database; //Field offset: 0x0
	private Locale m_SelectedLocale; //Field offset: 0x0

	private static LoadAllTablesOperation`2() { }

	public LoadAllTablesOperation`2() { }

	protected override void Destroy() { }

	protected override void Execute() { }

	public void Init(LocalizedDatabase<TTable, TEntry> database, Locale locale) { }

	private void LoadingCompleted(AsyncOperationHandle<IList<TTable>> obj) { }

}
