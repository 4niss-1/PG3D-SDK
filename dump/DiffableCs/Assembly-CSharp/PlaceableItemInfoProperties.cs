//Type is in global namespace

[CreateAssetMenu(fileName = "PlaceableItem_InfoProperties", menuName = "Rilisoft/SO/PlaceableItem InfoProperties")]
internal sealed class PlaceableItemInfoProperties : ScriptableObject
{
	private static PlaceableItemInfoProperties _instance; //Field offset: 0x0
	public List<InfoPropertyData> infoPropertiesList; //Field offset: 0x18
	public Dictionary<世丆丕丞不丘丑丗业, InfoPropertyData> _infoPropertiesDict; //Field offset: 0x20

	public Dictionary<世丆丕丞不丘丑丗业, InfoPropertyData> InfoPropertiesDict
	{
		 get { } //Length: 484
	}

	public static PlaceableItemInfoProperties Instance
	{
		 get { } //Length: 239
	}

	public PlaceableItemInfoProperties() { }

	public Dictionary<世丆丕丞不丘丑丗业, InfoPropertyData> get_InfoPropertiesDict() { }

	public static PlaceableItemInfoProperties get_Instance() { }

	public static InfoPropertyData 丘丌丒丛丅一丞丈下(PlaceableItemSettings 业丏丆丐三七丗丑丌, 世丆丕丞不丘丑丗业 丏专丙丑丈丆世上七) { }

	public static InfoPropertyData 丘丌丒丛丅一丞丈下(世丆丕丞不丘丑丗业 丟东丂丆丕丙丟丝丆, float 丒丂丐丘丂三丅丐丕) { }

	public static InfoPropertyData 丝丂七万与丐万丙三(PlaceableItemSettings 业丏丆丐三七丗丑丌, 世丆丕丞不丘丑丗业 丏专丙丑丈丆世上七) { }

}
