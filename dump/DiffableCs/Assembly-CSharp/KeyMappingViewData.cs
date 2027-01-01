//Type is in global namespace

[CreateAssetMenu(fileName = "KeyMappingViewData", menuName = "Rilisoft/SO/KeyMappingData")]
internal sealed class KeyMappingViewData : ScriptableObject
{
	[SerializeField]
	private List<KeyMappingTabData> keyMappingTabData; //Field offset: 0x18

	internal List<KeyMappingTabData> KeyMappingTabData
	{
		 get { } //Length: 5
	}

	public KeyMappingViewData() { }

	internal List<KeyMappingTabData> get_KeyMappingTabData() { }

	internal List<KeyActionData> 丌一一丏专丁丌丏丝(List<丈丆丈丂且丟丘丆三> 丗东丈丕业三与丕丛) { }

	internal Dictionary<KeyMappingTabData, List<KeyActionData>> 丑丏丙丆丒一三丈丁(List<丈丆丈丂且丟丘丆三> 丗东丈丕业三与丕丛) { }

}
