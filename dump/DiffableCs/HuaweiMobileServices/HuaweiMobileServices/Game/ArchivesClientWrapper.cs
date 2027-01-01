namespace HuaweiMobileServices.Game;

internal class ArchivesClientWrapper : JavaObjectWrapper, IArchivesClient
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<HMSException> <>9__8_3; //Field offset: 0x8
		public static Action<HMSException> <>9__8_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal void <ShowArchiveListIntent>b__8_1(HMSException onFailure) { }

		internal void <ShowArchiveListIntent>b__8_3(HMSException onFailure) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass8_0
	{
		public ArchivesClientWrapper <>4__this; //Field offset: 0x10
		public Action<ArchiveSummary> selectedAction; //Field offset: 0x18
		public Action<bool> addAction; //Field offset: 0x20
		public Action<AndroidIntent> <>9__2; //Field offset: 0x28

		public <>c__DisplayClass8_0() { }

		internal void <ShowArchiveListIntent>b__0(AndroidIntent result) { }

		internal void <ShowArchiveListIntent>b__2(AndroidIntent success) { }

	}

	private static readonly AndroidJavaClass sJavaClass; //Field offset: 0x0

	public ITask<int> LimitDetailsSize
	{
		 get { } //Length: 103
	}

	public ITask<int> LimitThumbnailSize
	{
		 get { } //Length: 103
	}

	private static ArchivesClientWrapper() { }

	public ArchivesClientWrapper(AndroidJavaObject javaObject) { }

	public ITask<ArchiveSummary> AddArchive(ArchiveDetails paramArchiveDetails, ArchiveSummaryUpdate paramArchiveSummaryUpdate, bool paramBoolean) { }

	public ITask<int> get_LimitDetailsSize() { }

	public ITask<int> get_LimitThumbnailSize() { }

	public ITask<IList<ArchiveSummary>> GetArchiveSummaryList(bool paramBoolean) { }

	public ITask<AndroidBitmap> GetThumbnail(string paramString) { }

	public ITask<OperationResult> LoadArchiveDetails(ArchiveSummary paramArchiveSummary) { }

	public ITask<OperationResult> LoadArchiveDetails(ArchiveSummary paramArchiveSummary, int paramInt) { }

	public ITask<OperationResult> LoadArchiveDetails(string paramString, int paramInt) { }

	public ITask<OperationResult> LoadArchiveDetails(string paramString) { }

	public ITask<ArchiveSummary> ParseSummary(AndroidBundle paramBundle) { }

	public ITask<string> RemoveArchive(ArchiveSummary paramArchiveSummary) { }

	public void ShowArchiveListIntent(string title, bool allowAddBtn, bool allowDeleteBtn, int maxArchive, Action<ArchiveSummary> selectedAction, Action<bool> addAction) { }

	public ITask<OperationResult> UpdateArchive(string paramString, ArchiveSummaryUpdate paramArchiveSummaryUpdate, ArchiveDetails paramArchiveDetails) { }

	public ITask<OperationResult> UpdateArchive(Archive paramArchive) { }

}
