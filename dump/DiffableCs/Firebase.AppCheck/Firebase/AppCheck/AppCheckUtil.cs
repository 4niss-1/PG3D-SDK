namespace Firebase.AppCheck;

internal sealed class AppCheckUtil
{
	internal delegate GetTokenFromCSharpDelegate
	{

		public GetTokenFromCSharpDelegate(object object, nint method) { }

		public virtual void Invoke(string appName, int key) { }

	}

	internal delegate TokenChangedDelegate
	{

		public TokenChangedDelegate(object object, nint method) { }

		public virtual void Invoke(string appName, nint tokenCPtr) { }

	}


	public static void FinishGetTokenCallback(int key, string token, long expireMs, int errorCode, string errorMessage) { }

	public static void SetGetTokenCallback(GetTokenFromCSharpDelegate getTokenCallback) { }

}
