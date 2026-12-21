namespace WearSkins;

internal sealed class 一丐上丞丟丏丐万丏
{
	[JsonProperty("t")]
	internal string Tag; //Field offset: 0x10
	[JsonProperty("i")]
	internal 丅丂丈丄丆丟专丟万 Index; //Field offset: 0x18
	[JsonProperty("ie")]
	internal bool IsEnable; //Field offset: 0x20
	[JsonProperty("pi")]
	internal 丅丂丈丄丆丟专丟万 ParentItemIndex; //Field offset: 0x24
	[JsonProperty("ni")]
	internal 丅丂丈丄丆丟专丟万 NotificationIndex; //Field offset: 0x2C
	[JsonProperty("c")]
	internal CategoryNames Category; //Field offset: 0x34
	[JsonProperty("r")]
	internal ItemRarity Rarity; //Field offset: 0x38
	[JsonProperty("l")]
	internal 丅丂丈丄丆丟专丟万 Level; //Field offset: 0x3C
	[JsonConverter(typeof(七丐丞丒业一一三世))]
	[JsonProperty("p")]
	internal 七丗丛丁丗与三不万 Price; //Field offset: 0x48
	[JsonProperty("tt")]
	internal string TextTitle; //Field offset: 0x88
	[JsonProperty("ti")]
	internal string TextInfo; //Field offset: 0x90

	public 一丐上丞丟丏丐万丏() { }

}
