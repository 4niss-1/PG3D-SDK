namespace PGCompany;

[JsonObject(MemberSerialization::OptIn (1))]
[世丞下丛不且专三丕(ConfigId::RatingConfig (43), 丄丏上丂且东不丄丐::NewtonSoftJson (1), True)]
internal sealed class 丝丄七丗世且丁丄与
{
	[JsonProperty("s")]
	internal Dictionary<三丌业丏专七丘三丕, List<List<丝且世丝丐业丏丂丟>>> ScoreResult; //Field offset: 0x10
	[JsonProperty("p")]
	internal List<float> leavePenalty; //Field offset: 0x18
	[JsonProperty("fp")]
	internal List<int> leavePenaltyFixed; //Field offset: 0x20

	public 丝丄七丗世且丁丄与() { }

	internal int 且上业专东万一丏世(三丌业丏专七丘三丕 丄东专丂下丁三丕三, RatingLeague 专下东东丌上三上丈, int 万七丆丛丅世且万不) { }

	internal int 丞上与上丟世不丙丙(三丌业丏专七丘三丕 丄东专丂下丁三丕三, RatingLeague 专下东东丌上三上丈) { }

}
