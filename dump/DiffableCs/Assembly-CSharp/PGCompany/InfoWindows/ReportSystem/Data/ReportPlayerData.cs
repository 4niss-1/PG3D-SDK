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

	public ReportPlayerData(int 丈丂丈一丂且业与丈, ReportCountExpiration 丅丟丐七万业丆下丝, List<ReportedPlayerExpiration> 丞丒且专一专丄丑东) { }

}
