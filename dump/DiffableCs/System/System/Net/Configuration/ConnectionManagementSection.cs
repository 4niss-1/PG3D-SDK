namespace System.Net.Configuration;

public sealed class ConnectionManagementSection : ConfigurationSection
{

	public ConnectionManagementElementCollection ConnectionManagement
	{
		 get { } //Length: 44
	}

	protected override ConfigurationPropertyCollection Properties
	{
		 get { } //Length: 44
	}

	public ConnectionManagementSection() { }

	public ConnectionManagementElementCollection get_ConnectionManagement() { }

	protected override ConfigurationPropertyCollection get_Properties() { }

}
