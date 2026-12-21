namespace PGCompany.DataObjects;

[与丆一丟丌丑丄三丕(ConfigId::HoldingPositions (122), 丛丆丆丝一不七不丂::NewtonSoftJson (1), True)]
internal class 丞不世丙丈且丆丅丈
{
	public class 丂且丌专丟一丟丘七
	{
		[JsonProperty("sl")]
		internal int spotLimit; //Field offset: 0x10
		[JsonProperty("lt")]
		internal int spotLifetime; //Field offset: 0x14
		[JsonProperty("cs")]
		internal bool spotComebackSpawn; //Field offset: 0x18
		[JsonProperty("ld")]
		internal int teamLoseDifference; //Field offset: 0x1C
		[JsonProperty("sd")]
		internal int spotSpawDelay; //Field offset: 0x20
		[JsonProperty("ct")]
		internal int spotCaptureTime; //Field offset: 0x24
		[JsonProperty("scs")]
		internal float spotCaptureSpeed; //Field offset: 0x28
		[JsonProperty("cc")]
		internal float spotCaptureCoeff; //Field offset: 0x2C
		[JsonProperty("cr")]
		internal bool enemySpotRollback; //Field offset: 0x30
		[JsonProperty("s")]
		internal float enemySpotRollbackCoeff; //Field offset: 0x34
		[JsonProperty("os")]
		internal bool playerOnSpot; //Field offset: 0x38
		[JsonProperty("ot")]
		internal bool oneTimeCapture; //Field offset: 0x39
		[JsonProperty("pc")]
		internal bool spotProgressCancel; //Field offset: 0x3A
		[JsonProperty("pct")]
		internal int spotProgressCancelTime; //Field offset: 0x3C
		[JsonProperty("act")]
		internal int spotAntiCaptureTime; //Field offset: 0x40
		[JsonProperty("acd")]
		internal int spotAntiCaptureDelay; //Field offset: 0x44
		[JsonProperty("sp")]
		internal int spotsPoint; //Field offset: 0x48
		[JsonProperty("pl")]
		internal int winPointLimit; //Field offset: 0x4C
		[JsonProperty("mt")]
		internal int matchTime; //Field offset: 0x50
		[JsonProperty("ltm")]
		internal bool largeTeams; //Field offset: 0x54

		public 丂且丌专丟一丟丘七() { }

	}

	[JsonProperty("dn")]
	internal string defaultLoadout; //Field offset: 0x10
	[JsonProperty("l")]
	internal Dictionary<String, 丂且丌专丟一丟丘七> loadouts; //Field offset: 0x18

	public 丞不世丙丈且丆丅丈() { }

}
