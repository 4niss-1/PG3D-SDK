//Type is in global namespace

[CreateAssetMenu(fileName = "PlaceableItem_InfoProperties", menuName = "Rilisoft/SO/PlaceableItem InfoProperties")]
internal sealed class PlaceableItemInfoProperties : ScriptableObject
{
	private static PlaceableItemInfoProperties _instance; //Field offset: 0x0
	public List<InfoPropertyData> infoPropertiesList; //Field offset: 0x18
	public Dictionary<丂不万丂东七不丟下, InfoPropertyData> _infoPropertiesDict; //Field offset: 0x20

	public Dictionary<丂不万丂东七不丟下, InfoPropertyData> InfoPropertiesDict
	{
		 get { } //Length: 484
	}

	public static PlaceableItemInfoProperties Instance
	{
		 get { } //Length: 239
	}

	public PlaceableItemInfoProperties() { }

	public Dictionary<丂不万丂东七不丟下, InfoPropertyData> get_InfoPropertiesDict() { }

	public static PlaceableItemInfoProperties get_Instance() { }

	public static InfoPropertyData 丂丝丄丒一丄不三丁(PlaceableItemSettings 丁东东一专业丐丘丆, 丂不万丂东七不丟下 丆丏丒丘丌丒一丕一) { }

	public static InfoPropertyData 与丒且丟丑丞下七一(PlaceableItemSettings 丁东东一专业丐丘丆, 丂不万丂东七不丟下 丆丏丒丘丌丒一丕一) { }

	public static InfoPropertyData 与丒且丟丑丞下七一(丂不万丂东七不丟下 丄业丛丛丑丁世丟丆, float 丁丗世下七丒丑丏丒) { }

}
