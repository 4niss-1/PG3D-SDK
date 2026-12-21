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

	public bool 七丁下丕东不丂三专
	{
		 get { } //Length: 5
		 set { } //Length: 16
	}

	public int 丑丞丑丟丅业不且丈
	{
		 get { } //Length: 4
		 set { } //Length: 16
	}

	public int 专丛业丝丝丂丌丂丒
	{
		 get { } //Length: 4
		 set { } //Length: 16
	}

	public int 且与丕一丈丕丏丙业
	{
		 get { } //Length: 4
		 set { } //Length: 16
	}

	public bool 丙丅与与丘丝东上与
	{
		 get { } //Length: 5
		 set { } //Length: 16
	}

	public int 丝世丘丐丟丆丛丗东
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

	public void set_CellHeight(int 丒丂丐丘丂三丅丐丕) { }

	public void set_CellWidth(int 丒丂丐丘丂三丅丐丕) { }

	public void set_Invert(bool 丒丂丐丘丂三丅丐丕) { }

	public void set_MaxHoirizontalCells(int 丒丂丐丘丂三丅丐丕) { }

	public void set_MaxVerticalCells(int 丒丂丐丘丂三丅丐丕) { }

	public void set_VerticalPriority(bool 丒丂丐丘丂三丅丐丕) { }

	[ContextMenu("UpdatePositions")]
	public void UpdatePositions() { }

}
