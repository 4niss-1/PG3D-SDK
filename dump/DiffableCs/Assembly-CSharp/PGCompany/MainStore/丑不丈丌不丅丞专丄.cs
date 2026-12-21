namespace PGCompany.MainStore;

internal class 丑不丈丌不丅丞专丄 : 丛丛三上丙东东三与, 丅上上七万丙丒丄丐
{
	internal enum 世丕业丑丌世丁丙丏 : int
	{
		None = 0,
		Rarity = 1,
		FirstItemName = 2,
		SkinAndUpgrade = 3,
	}

	public 世丕业丑丌世丁丙丏 丆丟丄业丆专丈丄丗; //Field offset: 0xD0
	public string 丐东三丟丆下丈丝丕; //Field offset: 0xD8
	public ItemRarity 东丏丆丏丄与丅丟丑; //Field offset: 0xE0
	public OfferItem 丘丕丌丅丘丕与万不; //Field offset: 0xE8
	public string 丄与丌丐丐一东丏丗; //Field offset: 0xF0
	[CompilerGenerated]
	private OfferModule <丒专丆三世丁下且丁>k__BackingField; //Field offset: 0xF8
	[CompilerGenerated]
	private string <不丁丂丙丑丑丑丅世>k__BackingField; //Field offset: 0x100
	[CompilerGenerated]
	private 丗丞丙丟且上丒与丗 <丙丙丐丗丂丑丌丌世>k__BackingField; //Field offset: 0x108

	[JsonProperty("offer-id", NullValueHandling = NullValueHandling::Ignore (1))]
	public private override string BindedOfferId
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	[JsonProperty("offer-module", NullValueHandling = NullValueHandling::Ignore (1))]
	public private override OfferModule OfferModule
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	[JsonIgnore]
	public private override 丗丞丙丟且上丒与丗 专丕丙丙万丟丂丏专
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	internal 丑不丈丌不丅丞专丄(StorePromotionConfig 东丄一丛上与丝丗丙, 丞丈丒一与专丄丝三 丙专专万万丄下丅业, OfferModule 丕上丆丕丙丑丂专东, 丗丞丙丟且上丒与丗 丈丂丐下且专丑丑丙) { }

	[CompilerGenerated]
	private void 丅东丘丁丛丟万丈与(OfferModule value) { }

	internal string 丆丒丗东丞丟七丞与() { }

	[CompilerGenerated]
	public override OfferModule 上业丏七丛丒丑丟丂() { }

	[CompilerGenerated]
	private void 下且丕丈世丟三不七(丗丞丙丟且上丒与丗 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	private void 丌丗丏东丞七丕丒一(string value) { }

	[CompilerGenerated]
	public override string 丙丄丘丁且一丕丐不() { }

	[CompilerGenerated]
	public override 丗丞丙丟且上丒与丗 丟丄丞丛世丕东丌丙() { }

}
