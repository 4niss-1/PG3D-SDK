namespace PGCompany.InfoWindows.ReportSystem.Data;

internal class ReportedPlayerExpiration : ExpirationDataValue
{
	[JsonProperty("i")]
	public int playerId; //Field offset: 0x18
	[JsonProperty("r")]
	public 丒上七一丑丄丁丕三 reportType; //Field offset: 0x1C
	[JsonProperty("a")]
	public bool isAi; //Field offset: 0x1D

	public ReportedPlayerExpiration(int 专业丙东丑七万且丕, long 丑丕丈且丗丌东丑丂, 丒上七一丑丄丁丕三 丂丝丄万丕丕丂丑丞, bool 丁下丅丝万丝上丞下) { }

}
