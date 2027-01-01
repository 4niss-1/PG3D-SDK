namespace HuaweiMobileServices.Game;

public class ArchiveSummaryUpdate : JavaObjectWrapper
{
	public class Builder : JavaObjectWrapper
	{

		public Builder(AndroidJavaObject javaObject) { }

		public Builder() { }

		public ArchiveSummaryUpdate Build() { }

		public Builder FromSummary(ArchiveSummary summary) { }

		public Builder SetActiveTime(long setActiveTime) { }

		public Builder SetCurrentProgress(long progressValue) { }

		public Builder SetDescInfo(string description) { }

		public Builder SetThumbnail(AndroidBitmap bitmap) { }

		public Builder SetThumbnailMimeType(string imageMimeType) { }

	}

	private static readonly string CLASS_NAME; //Field offset: 0x0
	private static readonly AndroidJavaClass sJavaClass; //Field offset: 0x8

	public Nullable<long> ActiveTime
	{
		 get { } //Length: 238
	}

	public Nullable<long> CurrentProgress
	{
		 get { } //Length: 238
	}

	public string DescInfo
	{
		 get { } //Length: 103
	}

	public AndroidBitmap Thumbnail
	{
		 get { } //Length: 103
	}

	public string ThumbnailMimeType
	{
		 get { } //Length: 103
	}

	private static ArchiveSummaryUpdate() { }

	public ArchiveSummaryUpdate(AndroidJavaObject javaObject) { }

	public Nullable<long> get_ActiveTime() { }

	public Nullable<long> get_CurrentProgress() { }

	public string get_DescInfo() { }

	public AndroidBitmap get_Thumbnail() { }

	public string get_ThumbnailMimeType() { }

}
