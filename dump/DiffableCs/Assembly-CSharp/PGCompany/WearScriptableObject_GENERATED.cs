namespace PGCompany;

public class WearScriptableObject_GENERATED : ScriptableObject
{
	[HideInInspector]
	[SerializeField]
	public string DictionaryInfosJson; //Field offset: 0x18
	[HideInInspector]
	[SerializeField]
	public string DictionaryWearInfoByIdJson; //Field offset: 0x20
	[HideInInspector]
	[SerializeField]
	public string DictionaryWearIdsJson; //Field offset: 0x28
	[HideInInspector]
	[SerializeField]
	public string WearIdConverterToServerJson; //Field offset: 0x30
	[HideInInspector]
	[SerializeField]
	public string WearIdConverterToOriginJson; //Field offset: 0x38
	public Dictionary<CategoryNames, List<丄丝丘三丘丒丅且下>> DictionaryInfos; //Field offset: 0x40
	public Dictionary<string, 丕下丂且丅丕丐丁丒> DictionaryWearInfoById; //Field offset: 0x48
	public Dictionary<CategoryNames, List<List<string>>> DictionaryWearIds; //Field offset: 0x50
	public Dictionary<string, int> WearIdConverterToServer; //Field offset: 0x58
	public Dictionary<int, string> WearIdConverterToOrigin; //Field offset: 0x60

	public WearScriptableObject_GENERATED() { }

	public void 丂东丄丁丗丒丛丟丕() { }

}
