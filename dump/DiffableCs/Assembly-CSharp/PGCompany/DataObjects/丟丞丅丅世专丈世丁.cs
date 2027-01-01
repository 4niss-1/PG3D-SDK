namespace PGCompany.DataObjects;

[世丞下丛不且专三丕(ConfigId::Domination (161), 丄丏上丂且东不丄丐::NewtonSoftJson (1), True)]
internal class 丟丞丅丅世专丈世丁
{
	internal class 丛丟丕丂丌丄且丟与
	{
		[JsonProperty("ct")]
		internal int spotCaptureTime; //Field offset: 0x10
		[JsonProperty("scs")]
		internal float spotCaptureSpeed; //Field offset: 0x14
		[JsonProperty("cc")]
		internal float spotCaptureCoeff; //Field offset: 0x18
		[JsonProperty("cr")]
		internal bool enemySpotRollback; //Field offset: 0x1C
		[JsonProperty("s")]
		internal float enemySpotRollbackCoeff; //Field offset: 0x20
		[JsonProperty("epb")]
		internal bool enemyPointBlock; //Field offset: 0x24
		[JsonProperty("pc")]
		internal bool spotProgressCancel; //Field offset: 0x25
		[JsonProperty("pct")]
		internal int spotProgressCancelTime; //Field offset: 0x28
		[JsonProperty("pco")]
		internal int pointCaptureOvertime; //Field offset: 0x2C
		[JsonProperty("meo")]
		internal int matchEndOvertime; //Field offset: 0x30
		[JsonProperty("mt")]
		internal int matchTime; //Field offset: 0x34

		public 丛丟丕丂丌丄且丟与() { }

	}

	[JsonProperty("dn")]
	internal string defaultLoadout; //Field offset: 0x10
	[JsonProperty("l")]
	internal Dictionary<string, 丛丟丕丂丌丄且丟与> loadouts; //Field offset: 0x18

	public 丟丞丅丅世专丈世丁() { }

}
