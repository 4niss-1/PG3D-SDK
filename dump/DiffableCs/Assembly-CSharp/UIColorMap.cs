//Type is in global namespace

[CreateAssetMenu(fileName = "NewColorMap", menuName = "UI/Color Map")]
public class UIColorMap : ScriptableObject
{
	internal struct Entry
	{
		public string state; //Field offset: 0x0
		public Color color; //Field offset: 0x8

	}

	public Entry[] entries; //Field offset: 0x18

	public UIColorMap() { }

	public Color 丂不丑丙且丆丅丂东(int 丄三东丂丘丅丅丄一) { }

	public Color 丂不丑丙且丆丅丂东(string 且专丆丑与丂丟不与) { }

}
