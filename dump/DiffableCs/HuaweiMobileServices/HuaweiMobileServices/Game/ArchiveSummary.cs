namespace HuaweiMobileServices.Game;

public class ArchiveSummary : JavaObjectWrapper
{

	public virtual long ActiveTime
	{
		 get { } //Length: 103
	}

	public virtual long CurrentProgress
	{
		 get { } //Length: 103
	}

	public virtual string DescInfo
	{
		 get { } //Length: 87
	}

	public virtual string FileName
	{
		 get { } //Length: 87
	}

	public virtual Player GamePlayer
	{
		 get { } //Length: 103
	}

	public virtual GameSummary GameSummary
	{
		 get { } //Length: 103
	}

	public virtual string Id
	{
		 get { } //Length: 87
	}

	public virtual long RecentUpdateTime
	{
		 get { } //Length: 103
	}

	public virtual float ThumbnailRatio
	{
		 get { } //Length: 103
	}

	public ArchiveSummary(AndroidJavaObject javaObject) { }

	public virtual long get_ActiveTime() { }

	public virtual long get_CurrentProgress() { }

	public virtual string get_DescInfo() { }

	public virtual string get_FileName() { }

	public virtual Player get_GamePlayer() { }

	public virtual GameSummary get_GameSummary() { }

	public virtual string get_Id() { }

	public virtual long get_RecentUpdateTime() { }

	public virtual float get_ThumbnailRatio() { }

	public virtual bool HasThumbnail() { }

}
