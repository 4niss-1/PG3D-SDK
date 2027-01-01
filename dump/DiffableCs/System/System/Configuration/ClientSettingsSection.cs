namespace System.Configuration;

public sealed class ClientSettingsSection : ConfigurationSection
{

	protected override ConfigurationPropertyCollection Properties
	{
		 get { } //Length: 44
	}

	public SettingElementCollection Settings
	{
		 get { } //Length: 44
	}

	public ClientSettingsSection() { }

	protected override ConfigurationPropertyCollection get_Properties() { }

	public SettingElementCollection get_Settings() { }

}
