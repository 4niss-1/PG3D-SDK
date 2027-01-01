namespace System.Net.Configuration;

public sealed class ConnectionManagementElement : ConfigurationElement
{

	public string Address
	{
		 get { } //Length: 44
		 set { } //Length: 44
	}

	public int MaxConnection
	{
		 get { } //Length: 44
		 set { } //Length: 44
	}

	protected override ConfigurationPropertyCollection Properties
	{
		 get { } //Length: 44
	}

	public ConnectionManagementElement() { }

	public ConnectionManagementElement(string address, int maxConnection) { }

	public string get_Address() { }

	public int get_MaxConnection() { }

	protected override ConfigurationPropertyCollection get_Properties() { }

	public void set_Address(string value) { }

	public void set_MaxConnection(int value) { }

}
