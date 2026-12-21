//Type is in global namespace

[CreateAssetMenu(fileName = "KeyMappingViewData", menuName = "Rilisoft/SO/KeyMappingData")]
internal sealed class KeyMappingViewData : ScriptableObject
{
	[SerializeField]
	private List<KeyMappingTabData> keyMappingTabData; //Field offset: 0x18

	internal List<KeyMappingTabData> KeyMappingTabData
	{
		internal get { } //Length: 5
	}

	public KeyMappingViewData() { }

	internal List<KeyMappingTabData> get_KeyMappingTabData() { }

	internal List<KeyActionData> 丏业丒且丁丅丙丂丑(List<不丐丕丌丑丕万东丈> 丕丙下丏丆专丕丈丞) { }

	internal Dictionary<KeyMappingTabData, List`1<KeyActionData>> 专上丛业业七丏丙丏(List<不丐丕丌丑丕万东丈> 丕丙下丏丆专丕丈丞) { }

}
