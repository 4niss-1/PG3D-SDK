namespace System.Net.NetworkInformation;

internal class Win32IPGlobalProperties : IPGlobalProperties
{

	public override string DomainName
	{
		 get { } //Length: 31
	}

	public Win32IPGlobalProperties() { }

	public override string get_DomainName() { }

}
