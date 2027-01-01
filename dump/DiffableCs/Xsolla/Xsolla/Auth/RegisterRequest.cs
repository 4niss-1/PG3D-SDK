namespace Xsolla.Auth;

internal class RegisterRequest
{
	public string username; //Field offset: 0x10
	public string password; //Field offset: 0x18
	public string email; //Field offset: 0x20
	public Nullable<bool> accept_consent; //Field offset: 0x28
	public List<string> fields; //Field offset: 0x30
	public Nullable<int> promo_email_agreement; //Field offset: 0x38

	public RegisterRequest() { }

}
