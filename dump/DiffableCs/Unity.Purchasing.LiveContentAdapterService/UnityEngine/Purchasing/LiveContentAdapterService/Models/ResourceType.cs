namespace UnityEngine.Purchasing.LiveContentAdapterService.Models;

[JsonConverter(typeof(StringEnumConverter))]
[Preserve]
internal enum ResourceType
{
	File = 1,
	Config = 2,
	All = 3,
}
