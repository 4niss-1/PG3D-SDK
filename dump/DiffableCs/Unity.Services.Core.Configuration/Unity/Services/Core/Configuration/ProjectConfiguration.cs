namespace Unity.Services.Core.Configuration;

internal class ProjectConfiguration : IProjectConfiguration, IServiceComponent
{
	private readonly IReadOnlyDictionary<string, ConfigurationEntry> m_ConfigValues; //Field offset: 0x10
	[CompilerGenerated]
	private readonly IJsonSerializer <Serializer>k__BackingField; //Field offset: 0x18

	public ProjectConfiguration(IReadOnlyDictionary<string, ConfigurationEntry> configValues, IJsonSerializer serializer) { }

	public string GetString(string key, string defaultValue = null) { }

}
