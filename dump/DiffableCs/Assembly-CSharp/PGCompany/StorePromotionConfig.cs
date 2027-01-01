namespace PGCompany;

internal class StorePromotionConfig
{
	[CompilerGenerated]
	private 丄东东丂丐世丂且丟 <Type>k__BackingField; //Field offset: 0x10
	[JsonIgnore]
	private StorePromotionSettings _settings; //Field offset: 0x18
	[JsonIgnore]
	private Func<丌丗七丂丁丄丄业丛, StorePromotionSettings> _conditionalSettings; //Field offset: 0x20
	[JsonIgnore]
	private 丌丗七丂丁丄丄业丛 _currentPlace; //Field offset: 0x28
	[JsonProperty("i", NullValueHandling = NullValueHandling::Ignore (1))]
	private 丂丑丈丘七七业丏专 _identificatorContainer; //Field offset: 0x30

	[JsonIgnore]
	internal 丄且丆专丆丏与丂丆 Identificator
	{
		 get { } //Length: 27
	}

	[JsonProperty("s", NullValueHandling = NullValueHandling::Ignore (1))]
	internal StorePromotionSettings Settings
	{
		 get { } //Length: 37
		 set { } //Length: 13
	}

	[JsonProperty("t")]
	internal 丄东东丂丐世丂且丟 Type
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	[Obsolete("this constructor only for serializator !!!", True)]
	internal StorePromotionConfig() { }

	internal StorePromotionConfig(丄东东丂丐世丂且丟 丝下专丂下与丛东丏, StorePromotionSettings 丙丈三丘丄与丙丁东, 丄且丆专丆丏与丂丆 万丙丌世东丑与丛下, Func<丌丗七丂丁丄丄业丛, StorePromotionSettings> 丝三丝业丕一七丟丞 = null) { }

	internal 丄且丆专丆丏与丂丆 get_Identificator() { }

	internal StorePromotionSettings get_Settings() { }

	[CompilerGenerated]
	internal 丄东东丂丐世丂且丟 get_Type() { }

	internal void set_Settings(StorePromotionSettings value) { }

	[CompilerGenerated]
	private void set_Type(丄东东丂丐世丂且丟 value) { }

	public override string ToString() { }

	internal void 丅丒丈丄东东丘世业(丌丗七丂丁丄丄业丛 万七丆丛丅世且万不) { }

}
