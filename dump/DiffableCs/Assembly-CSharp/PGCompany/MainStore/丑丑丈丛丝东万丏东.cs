namespace PGCompany.MainStore;

internal class 丑丑丈丛丝东万丏东 : 丞丂专丑业丏七东丈, 丅丒丕丘丘东丑丏丂
{
	public enum 丘丝不丄丐与不万丏
	{
		None = 0,
		Rarity = 1,
		FirstItemName = 2,
		SkinAndUpgrade = 3,
	}

	public 丘丝不丄丐与不万丏 丏丙三丝丝万三不与; //Field offset: 0xD0
	public string 七万不三业丆丟一专; //Field offset: 0xD8
	public ItemRarity 业丁丒七丗专丄三且; //Field offset: 0xE0
	public OfferItem 丒与丆丐丘丅丕三丆; //Field offset: 0xE8
	public string 三七丆丑丏东专三三; //Field offset: 0xF0
	[CompilerGenerated]
	private OfferModule <丄丘丑世与丂三丄世>k__BackingField; //Field offset: 0xF8
	[CompilerGenerated]
	private string <三丕上丘丁三丕专专>k__BackingField; //Field offset: 0x100
	[CompilerGenerated]
	private 东七丑与丑丛丐丙丝 <丕丘万万东丁世丏丒>k__BackingField; //Field offset: 0x108

	[JsonProperty("offer-id", NullValueHandling = NullValueHandling::Ignore (1))]
	public string BindedOfferId
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	[JsonProperty("offer-module", NullValueHandling = NullValueHandling::Ignore (1))]
	public OfferModule OfferModule
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	[JsonIgnore]
	public 东七丑与丑丛丐丙丝 丒丈丑丗丆七丆世丕
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	internal 丑丑丈丛丝东万丏东(StorePromotionConfig 丈丑丛且丌丄上东丄, 万世万丒丅丌业丟东 丌且丘与丂七丑丗丂, OfferModule 丕丌下东东丈上业丏, 东七丑与丑丛丐丙丝 七丏与丑下丒世丂专) { }

	[CompilerGenerated]
	public string 丅七丁三丕丛不一丈() { }

	[CompilerGenerated]
	public OfferModule 上丐丐丞丏丐三丐且() { }

	[CompilerGenerated]
	private void 不上丛不丘丏丞一丙(OfferModule value) { }

	[CompilerGenerated]
	private void 丒与丅丈丈下东业丂(东七丑与丑丛丐丙丝 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	private void 丘丐丐丅丛丟丏丕且(string value) { }

	internal string 业上丌丝丒丈七世七() { }

	[CompilerGenerated]
	public 东七丑与丑丛丐丙丝 东丞专一专东丄丈上() { }

}
