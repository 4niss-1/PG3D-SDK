namespace HuaweiMobileServices.Id;

public class HuaweiIdAuthParams : JavaObjectWrapper
{
	private static readonly AndroidJavaClass sJavaClass; //Field offset: 0x0
	public static readonly Scope SCOPE_GAMES; //Field offset: 0x8
	public static readonly HuaweiIdAuthParams DEFAULT_AUTH_REQUEST_PARAM; //Field offset: 0x10
	public static readonly HuaweiIdAuthParams DEFAULT_AUTH_REQUEST_PARAM_GAME; //Field offset: 0x18

	public virtual IList<PermissionInfo> PermissionInfos
	{
		 get { } //Length: 103
	}

	public virtual IList<Scope> RequestScopeList
	{
		 get { } //Length: 103
	}

	public virtual Scope[] ScopeArray
	{
		 get { } //Length: 103
	}

	private static HuaweiIdAuthParams() { }

	public HuaweiIdAuthParams(AndroidJavaObject javaObject) { }

	public virtual IList<PermissionInfo> get_PermissionInfos() { }

	public virtual IList<Scope> get_RequestScopeList() { }

	public virtual Scope[] get_ScopeArray() { }

}
