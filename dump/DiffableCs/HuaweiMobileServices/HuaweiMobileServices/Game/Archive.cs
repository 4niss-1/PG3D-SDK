namespace HuaweiMobileServices.Game;

public class Archive : JavaObjectWrapper
{

	public virtual ArchiveDetails Details
	{
		 get { } //Length: 103
	}

	public virtual ArchiveSummary Summary
	{
		 get { } //Length: 103
	}

	public Archive(AndroidJavaObject javaObject) { }

	public virtual ArchiveDetails get_Details() { }

	public virtual ArchiveSummary get_Summary() { }

}
