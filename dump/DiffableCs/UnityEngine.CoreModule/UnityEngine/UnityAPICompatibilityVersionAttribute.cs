namespace UnityEngine;

[AttributeUsage(AttributeTargets::Assembly (1), AllowMultiple = False)]
public class UnityAPICompatibilityVersionAttribute : Attribute
{
	private string _version; //Field offset: 0x10
	private string[] _configurationAssembliesHashes; //Field offset: 0x18

	public UnityAPICompatibilityVersionAttribute(string version, string[] configurationAssembliesHashes) { }

}
