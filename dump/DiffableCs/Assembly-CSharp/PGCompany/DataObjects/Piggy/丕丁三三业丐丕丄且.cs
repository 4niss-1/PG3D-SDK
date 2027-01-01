namespace PGCompany.DataObjects.Piggy;

public sealed class 丕丁三三业丐丕丄且
{
	[JsonProperty("pt")]
	internal 丝且世丝丐业丏丂丟 Cohort; //Field offset: 0x10
	[JsonProperty("cn")]
	internal string Name; //Field offset: 0x18
	[JsonProperty(PropertyName = "ca", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal List<丅丑丌丄万丌丅丁丈> ConditionAttributeDatas; //Field offset: 0x20

	public 丕丁三三业丐丕丄且() { }

}
