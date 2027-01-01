namespace HuaweiMobileServices.Id;

public class PermissionInfo : JavaObjectWrapper
{
	private static readonly string CLASS_NAME; //Field offset: 0x0

	public virtual string AppID
	{
		 get { } //Length: 87
	}

	public virtual string PackageName
	{
		 get { } //Length: 87
	}

	public virtual string Permission
	{
		 get { } //Length: 87
	}

	private static PermissionInfo() { }

	public PermissionInfo() { }

	public PermissionInfo(string appID, string packageName, string permission) { }

	public virtual string get_AppID() { }

	public virtual string get_PackageName() { }

	public virtual string get_Permission() { }

	public virtual PermissionInfo SetPermissionUri(string uri) { }

}
