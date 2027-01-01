namespace PGCompany.DataObjects;

[JsonObject(MemberSerialization::OptIn (1))]
internal class 丁丘世丕丆不丅丙丙
{
	[JsonProperty("a")]
	internal bool Active; //Field offset: 0x10
	[JsonProperty("p")]
	internal List<int> SpinPrice; //Field offset: 0x18
	[JsonProperty("c")]
	internal List<int> SpinCoinsCompensation; //Field offset: 0x20
	[JsonProperty("v")]
	internal int Version; //Field offset: 0x28

	public 丁丘世丕丆不丅丙丙() { }

}
