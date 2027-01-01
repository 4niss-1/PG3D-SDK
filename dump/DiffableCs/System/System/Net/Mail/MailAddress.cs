namespace System.Net.Mail;

public class MailAddress
{
	private static readonly EncodedStreamFactory s_encoderFactory; //Field offset: 0x0
	private readonly Encoding _displayNameEncoding; //Field offset: 0x10
	private readonly string _displayName; //Field offset: 0x18
	private readonly string _userName; //Field offset: 0x20
	private readonly string _host; //Field offset: 0x28

	public string Address
	{
		 get { } //Length: 65
	}

	public string DisplayName
	{
		 get { } //Length: 5
	}

	private string SmtpAddress
	{
		 get { } //Length: 130
	}

	private static MailAddress() { }

	internal MailAddress(string displayName, string userName, string domain) { }

	public MailAddress(string address) { }

	public MailAddress(string address, string displayName, Encoding displayNameEncoding) { }

	public override bool Equals(object value) { }

	public string get_Address() { }

	public string get_DisplayName() { }

	private string get_SmtpAddress() { }

	public override int GetHashCode() { }

	public override string ToString() { }

}
