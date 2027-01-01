namespace Rilisoft;

[ExecuteInEditMode]
internal class BasicGrid : MonoBehaviour
{
	[SerializeField]
	private int _cellWidth; //Field offset: 0x20
	[SerializeField]
	private int _cellHeight; //Field offset: 0x24
	[SerializeField]
	private int _maxHoirizontalCells; //Field offset: 0x28
	[SerializeField]
	private int _maxVerticalCells; //Field offset: 0x2C
	[SerializeField]
	private bool _verticalPriority; //Field offset: 0x30
	[SerializeField]
	private bool _invert; //Field offset: 0x31

	public int 丁丞丌丂且丙丐且丝
	{
		 get { } //Length: 4
		 set { } //Length: 16
	}

	public bool 丂丅一丛一丈丟丕丞
	{
		 get { } //Length: 5
		 set { } //Length: 16
	}

	public int 下丗丙丟丞万丏万丏
	{
		 get { } //Length: 4
		 set { } //Length: 16
	}

	public bool 丏丆丒丄一丝丘丙上
	{
		 get { } //Length: 5
		 set { } //Length: 16
	}

	public int 丘丑丄丛下丄丛丈丈
	{
		 get { } //Length: 4
		 set { } //Length: 16
	}

	public int 丙丟且丁丏世丆业且
	{
		 get { } //Length: 4
		 set { } //Length: 16
	}

	public BasicGrid() { }

	public int get_CellHeight() { }

	public int get_CellWidth() { }

	public bool get_Invert() { }

	public int get_MaxHoirizontalCells() { }

	public int get_MaxVerticalCells() { }

	public bool get_VerticalPriority() { }

	public void set_CellHeight(int 丁丗世下七丒丑丏丒) { }

	public void set_CellWidth(int 丁丗世下七丒丑丏丒) { }

	public void set_Invert(bool 丁丗世下七丒丑丏丒) { }

	public void set_MaxHoirizontalCells(int 丁丗世下七丒丑丏丒) { }

	public void set_MaxVerticalCells(int 丁丗世下七丒丑丏丒) { }

	public void set_VerticalPriority(bool 丁丗世下七丒丑丏丒) { }

	[ContextMenu("UpdatePositions")]
	public void UpdatePositions() { }

}
