//Type is in global namespace

[CreateAssetMenu(fileName = "NewColorMap", menuName = "UI/Color Map")]
public class UIColorMap : ScriptableObject
{
	public struct Entry
	{
		public string state; //Field offset: 0x0
		public Color color; //Field offset: 0x8

	}

	public Entry[] entries; //Field offset: 0x18

	public UIColorMap() { }

	public Color 丒丗下万丌不上上丘(int 丒丐丑万丝丗七丕丑) { }

	public Color 丒丗下万丌不上上丘(string 下上丞丐专三丁三丕) { }

}
