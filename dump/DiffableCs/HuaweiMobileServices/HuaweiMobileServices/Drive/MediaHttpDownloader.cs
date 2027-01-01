namespace HuaweiMobileServices.Drive;

public class MediaHttpDownloader : JavaObjectWrapper
{
	public enum DownloadState
	{
		NOT_STARTED = 0,
		MEDIA_IN_PROGRESS = 1,
		MEDIA_COMPLETE = 2,
	}

	public static readonly AndroidJavaClass sJavaClass; //Field offset: 0x0

	public virtual MediaHttpDownloaderProgressListenerWrapper GetProgressListener
	{
		 get { } //Length: 103
	}

	public virtual Nullable<double> Progress
	{
		 get { } //Length: 177
	}

	public virtual Nullable<long> TotalTimeRequired
	{
		 get { } //Length: 177
	}

	private static MediaHttpDownloader() { }

	public MediaHttpDownloader(AndroidJavaObject javaObject) { }

	public virtual MediaHttpDownloaderProgressListenerWrapper get_GetProgressListener() { }

	public virtual Nullable<double> get_Progress() { }

	public virtual Nullable<long> get_TotalTimeRequired() { }

	public MediaHttpDownloader SetContentRange(long var1, long var3) { }

	public virtual MediaHttpDownloader SetDirectDownloadEnabled(bool paramBoolean) { }

	public virtual MediaHttpDownloader SetProgressListener(MediaHttpDownloaderProgressListenerWrapper progressListener) { }

}
