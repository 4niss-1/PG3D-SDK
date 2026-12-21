namespace PGCompany.DataObjects;

[与丆一丟丌丑丄三丕(ConfigId::Mutation (134), 丛丆丆丝一不七不丂::NewtonSoftJson (1), True)]
internal class 丟丗一且与上万丌丙
{
	public class 丐丌与丌三丝一丕丗
	{
		[JsonProperty("mp")]
		internal string ModePresetName; //Field offset: 0x10
		[JsonProperty("mst")]
		internal double MutationStartTime; //Field offset: 0x18
		[JsonProperty("msq")]
		internal int MutantStartQuantity; //Field offset: 0x20
		[JsonProperty("mit")]
		internal double MutantImmortalTime; //Field offset: 0x28
		[JsonProperty("rt")]
		internal double RespawnTime; //Field offset: 0x30
		[JsonProperty("ct")]
		internal double ChoosingTime; //Field offset: 0x38
		[JsonProperty("spt")]
		internal double SuicidePenaltyTime; //Field offset: 0x40
		[JsonProperty("mt")]
		internal double MatchTime; //Field offset: 0x48
		[JsonProperty("cp")]
		internal string CharPresetID; //Field offset: 0x50

		public 丐丌与丌三丝一丕丗() { }

	}

	[JsonProperty("dn")]
	internal string DefaultLoadout; //Field offset: 0x10
	[JsonProperty("ml")]
	internal Dictionary<String, 丐丌与丌三丝一丕丗> ModeLoadouts; //Field offset: 0x18
	[JsonProperty("cl")]
	internal Dictionary<String, 丄丘丕丄与丕世丗丟> CharLoadouts; //Field offset: 0x20

	public 丟丗一且与上万丌丙() { }

}
