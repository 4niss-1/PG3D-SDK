namespace PGCompany.DataObjects.Piggy;

public sealed class 世一丌丝丝七丏专世
{
	[JsonProperty("pt")]
	internal 丅丂丈丄丆丟专丟万 Cohort; //Field offset: 0x10
	[JsonProperty("cn")]
	internal string Name; //Field offset: 0x18
	[JsonProperty(PropertyName = "ca", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal List<丞世世丑七丗专丙下> ConditionAttributeDatas; //Field offset: 0x20

	public 世一丌丝丝七丏专世() { }

}
