namespace HuaweiMobileServices.Id;

public class AuthHuaweiId : JavaObjectWrapper
{

	public virtual string AccessToken
	{
		 get { } //Length: 87
	}

	public virtual string AgeRange
	{
		 get { } //Length: 87
	}

	public virtual string AuthorizationCode
	{
		 get { } //Length: 87
	}

	public virtual ISet<Scope> AuthorizedScopes
	{
		 get { } //Length: 201
	}

	public virtual string AvatarUriString
	{
		 get { } //Length: 87
	}

	public virtual string CountryCode
	{
		 get { } //Length: 87
	}

	public virtual string DisplayName
	{
		 get { } //Length: 87
	}

	public virtual string Email
	{
		 get { } //Length: 87
	}

	public virtual long ExpirationTimeSecs
	{
		 get { } //Length: 103
	}

	public virtual bool Expired
	{
		 get { } //Length: 103
	}

	public virtual ISet<Scope> ExtensionScopes
	{
		 get { } //Length: 166
	}

	public virtual string FamilyName
	{
		 get { } //Length: 87
	}

	public virtual int Gender
	{
		 get { } //Length: 103
	}

	public virtual string GivenName
	{
		 get { } //Length: 87
	}

	public virtual AndroidAccount HuaweiAccount
	{
		 get { } //Length: 252
	}

	public virtual string IdToken
	{
		 get { } //Length: 87
	}

	public virtual string OpenId
	{
		 get { } //Length: 87
	}

	public virtual ISet<Scope> RequestedScopes
	{
		 get { } //Length: 166
	}

	public virtual string ServiceCountryCode
	{
		 get { } //Length: 87
	}

	public virtual int Status
	{
		 get { } //Length: 103
	}

	public virtual string Uid
	{
		 get { } //Length: 87
	}

	public virtual string UnionId
	{
		 get { } //Length: 87
	}

	public AuthHuaweiId(AndroidJavaObject javaObject) { }

	public virtual string get_AccessToken() { }

	public virtual string get_AgeRange() { }

	public virtual string get_AuthorizationCode() { }

	public virtual ISet<Scope> get_AuthorizedScopes() { }

	public virtual string get_AvatarUriString() { }

	public virtual string get_CountryCode() { }

	public virtual string get_DisplayName() { }

	public virtual string get_Email() { }

	public virtual long get_ExpirationTimeSecs() { }

	public virtual bool get_Expired() { }

	public virtual ISet<Scope> get_ExtensionScopes() { }

	public virtual string get_FamilyName() { }

	public virtual int get_Gender() { }

	public virtual string get_GivenName() { }

	public virtual AndroidAccount get_HuaweiAccount() { }

	public virtual string get_IdToken() { }

	public virtual string get_OpenId() { }

	public virtual ISet<Scope> get_RequestedScopes() { }

	public virtual string get_ServiceCountryCode() { }

	public virtual int get_Status() { }

	public virtual string get_Uid() { }

	public virtual string get_UnionId() { }

	public virtual AuthHuaweiId RequestExtraScopes(IList<Scope> list) { }

}
