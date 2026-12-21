namespace PGCompany.InfoWindows.ReportSystem.Data;

internal sealed class ReportPlayerData
{
	[JsonProperty("l")]
	public int limit; //Field offset: 0x10
	[JsonProperty("c")]
	public ReportCountExpiration reportCount; //Field offset: 0x18
	[JsonProperty("r")]
	public List<ReportedPlayerExpiration> reports; //Field offset: 0x20

	public ReportPlayerData() { }

	public ReportPlayerData(int 丁丆丅与丟丟一丙丘, ReportCountExpiration 丈丝东与不丘下上丌, List<ReportedPlayerExpiration> 万丝东丄丐丝丟万丄) { }

}
