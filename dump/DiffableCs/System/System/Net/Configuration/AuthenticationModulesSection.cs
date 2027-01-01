namespace System.Net.Configuration;

public sealed class AuthenticationModulesSection : ConfigurationSection
{

	public AuthenticationModuleElementCollection AuthenticationModules
	{
		 get { } //Length: 44
	}

	protected override ConfigurationPropertyCollection Properties
	{
		 get { } //Length: 44
	}

	public AuthenticationModulesSection() { }

	public AuthenticationModuleElementCollection get_AuthenticationModules() { }

	protected override ConfigurationPropertyCollection get_Properties() { }

	protected override void InitializeDefault() { }

	protected override void PostDeserialize() { }

}
