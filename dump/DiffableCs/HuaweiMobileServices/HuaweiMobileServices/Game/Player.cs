namespace HuaweiMobileServices.Game;

public class Player : JavaObjectWrapper
{

	public virtual string AccessToken
	{
		 get { } //Length: 87
	}

	public virtual string DisplayName
	{
		 get { } //Length: 87
	}

	public virtual string HiResImageUri
	{
		 get { } //Length: 87
	}

	public virtual string IconImageUri
	{
		 get { } //Length: 87
	}

	public virtual int Level
	{
		 get { } //Length: 103
	}

	public virtual string OpenId
	{
		 get { } //Length: 87
	}

	public virtual string OpenIdSign
	{
		 get { } //Length: 87
	}

	public virtual string PlayerId
	{
		 get { } //Length: 87
	}

	public virtual string PlayerSign
	{
		 get { } //Length: 87
	}

	public virtual string SignTs
	{
		 get { } //Length: 87
	}

	public virtual string UnionId
	{
		 get { } //Length: 87
	}

	public Player(AndroidJavaObject javaObject) { }

	public Player(string json, AuthHuaweiId authHuaweiId) { }

	public virtual string get_AccessToken() { }

	public virtual string get_DisplayName() { }

	public virtual string get_HiResImageUri() { }

	public virtual string get_IconImageUri() { }

	public virtual int get_Level() { }

	public virtual string get_OpenId() { }

	public virtual string get_OpenIdSign() { }

	public virtual string get_PlayerId() { }

	public virtual string get_PlayerSign() { }

	public virtual string get_SignTs() { }

	public virtual string get_UnionId() { }

	public virtual bool HasHiResImage() { }

	public virtual bool HasIconImage() { }

}
