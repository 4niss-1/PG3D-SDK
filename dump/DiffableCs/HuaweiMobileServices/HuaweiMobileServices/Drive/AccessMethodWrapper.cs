namespace HuaweiMobileServices.Drive;

internal class AccessMethodWrapper : AndroidJavaProxy
{
	private readonly Func<string> mListener; //Field offset: 0x20

	internal AccessMethodWrapper(Func<string> listener) { }

	public string RefreshToken() { }

}
