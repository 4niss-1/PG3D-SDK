namespace UnityEngine.Localization.Operations;

internal class PreloadDatabaseOperation`2
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c<TTable, TEntry> <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal PreloadDatabaseOperation<TTable, TEntry> <.cctor>b__17_0() { }

	}

	public static readonly ObjectPool<PreloadDatabaseOperation<TTable, TEntry>> Pool; //Field offset: 0x0
	private readonly Action<AsyncOperationHandle> m_CompleteOperation; //Field offset: 0x0
	private readonly Action<AsyncOperationHandle<IList<AsyncOperationHandle>>> m_CompleteGenericGroup; //Field offset: 0x0
	private LocalizedDatabase<TTable, TEntry> m_Database; //Field offset: 0x0

	protected override string DebugName
	{
		 get { } //Length: 84
	}

	protected override float Progress
	{
		 get { } //Length: 166
	}

	private static PreloadDatabaseOperation`2() { }

	public PreloadDatabaseOperation`2() { }

	private void CompleteGenericGroup(AsyncOperationHandle<IList<AsyncOperationHandle>> operationHandle) { }

	private void CompleteOperation(AsyncOperationHandle operationHandle) { }

	protected override void Destroy() { }

	protected override void Execute() { }

	protected override string get_DebugName() { }

	protected override float get_Progress() { }

	private void GetAllFallbackLocales(Locale current, HashSet<Locale> locales) { }

	public void Init(LocalizedDatabase<TTable, TEntry> database) { }

	private AsyncOperationHandle PreloadLocale(Locale locale) { }

	private void PreloadLocales(ICollection<Locale> locales) { }

}
