namespace PGCompany.InfoWindows.ReportSystem.Data;

internal class ReportedPlayerExpiration : ExpirationDataValue
{
	[JsonProperty("i")]
	public int playerId; //Field offset: 0x18
	[JsonProperty("r")]
	public 一丞丈丁专丌一与丆 reportType; //Field offset: 0x1C
	[JsonProperty("a")]
	public bool isAi; //Field offset: 0x1D

	public ReportedPlayerExpiration(int 丝丑七丌万丁丆七丏, long 丂业丏丂丄丐七丘丁, 一丞丈丁专丌一与丆 不丁丁丏丑丒丙东丗, bool 丐丛丛丐专下三世丑) { }

}
