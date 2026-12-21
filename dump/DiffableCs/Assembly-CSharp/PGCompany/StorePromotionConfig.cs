namespace PGCompany;

internal class StorePromotionConfig
{
	[CompilerGenerated]
	private 东丞一业丞与丌丘丞 <Type>k__BackingField; //Field offset: 0x10
	[JsonIgnore]
	private StorePromotionSettings _settings; //Field offset: 0x18
	[JsonIgnore]
	private Func<丕丈不万丄三且丆丝, StorePromotionSettings> _conditionalSettings; //Field offset: 0x20
	[JsonIgnore]
	private 丕丈不万丄三且丆丝 _currentPlace; //Field offset: 0x28
	[JsonProperty("i", NullValueHandling = NullValueHandling::Ignore (1))]
	private 七丙丂丂不不丆丄丘 _identificatorContainer; //Field offset: 0x30

	[JsonIgnore]
	internal 丕上丂丑丗丈且丝丘 Identificator
	{
		internal get { } //Length: 27
	}

	[JsonProperty("s", NullValueHandling = NullValueHandling::Ignore (1))]
	internal StorePromotionSettings Settings
	{
		internal get { } //Length: 37
		internal set { } //Length: 13
	}

	[JsonProperty("t")]
	internal 东丞一业丞与丌丘丞 Type
	{
		[CompilerGenerated]
		internal get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	[Obsolete("this constructor only for serializator !!!", True)]
	internal StorePromotionConfig() { }

	internal StorePromotionConfig(东丞一业丞与丌丘丞 丟丆丆丐丝丙万丑且, StorePromotionSettings 三东丄三一且丈专丄, 丕上丂丑丗丈且丝丘 业丌丝丈丛业与丒业, Func<丕丈不万丄三且丆丝, StorePromotionSettings> 丛且丈丂丅一万丛丒 = null) { }

	internal 丕上丂丑丗丈且丝丘 get_Identificator() { }

	internal StorePromotionSettings get_Settings() { }

	[CompilerGenerated]
	internal 东丞一业丞与丌丘丞 get_Type() { }

	internal void set_Settings(StorePromotionSettings value) { }

	[CompilerGenerated]
	private void set_Type(东丞一业丞与丌丘丞 value) { }

	public virtual string ToString() { }

	internal void 丝丟专丕专丐东丙丅(丕丈不万丄三且丆丝 丅东下七世丛丞万七) { }

}
