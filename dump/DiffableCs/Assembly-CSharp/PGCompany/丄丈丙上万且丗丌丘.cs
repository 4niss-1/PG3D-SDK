namespace PGCompany;

[JsonObject(MemberSerialization::OptIn (1))]
[与丆一丟丌丑丄三丕(ConfigId::RatingConfig (43), 丛丆丆丝一不七不丂::NewtonSoftJson (1), True)]
internal sealed class 丄丈丙上万且丗丌丘
{
	[JsonProperty("s")]
	internal Dictionary<丅丐不丈丐下丒丝丈, List`1<List`1<丅丂丈丄丆丟专丟万>>> ScoreResult; //Field offset: 0x10
	[JsonProperty("p")]
	internal List<Single> leavePenalty; //Field offset: 0x18
	[JsonProperty("fp")]
	internal List<Int32> leavePenaltyFixed; //Field offset: 0x20

	public 丄丈丙上万且丗丌丘() { }

	internal int 丆丁丙丅下丘丆丁丝(丅丐不丈丐下丒丝丈 七丌专且丌业与丒万, RatingLeague 业丒上丟丕丄丄一丂) { }

	internal int 不专丈万一东业丛丗(丅丐不丈丐下丒丝丈 七丌专且丌业与丒万, RatingLeague 业丒上丟丕丄丄一丂, int 丅东下七世丛丞万七) { }

}
