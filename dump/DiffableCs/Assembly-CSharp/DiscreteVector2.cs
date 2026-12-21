//Type is in global namespace

internal struct DiscreteVector2
{
	[JsonProperty("x")]
	[SerializeField]
	private int _x; //Field offset: 0x0
	[JsonProperty("y")]
	[SerializeField]
	private int _y; //Field offset: 0x4

	internal HexCoords HexCoords
	{
		internal get { } //Length: 101
	}

	internal HexPosition HexPosition
	{
		internal get { } //Length: 161
	}

	internal int X
	{
		internal get { } //Length: 3
	}

	internal int Y
	{
		internal get { } //Length: 4
	}

	internal DiscreteVector2(int 且三业与丅一丐丒丝, int 丞丘丞丒丅三三丞丅) { }

	internal DiscreteVector2(Vector3 且丙丆丆丗且万丞丐) { }

	internal DiscreteVector2(Vector2 丘丁三且丙丂丌世丄) { }

	public virtual bool Equals(object 丅丆丏丄七丂丑世七) { }

	internal HexCoords get_HexCoords() { }

	internal HexPosition get_HexPosition() { }

	internal int get_X() { }

	internal int get_Y() { }

	public virtual int GetHashCode() { }

	public virtual string ToString() { }

	public static bool 七丙丌业丑丈七下一(DiscreteVector2 丈一丑上丐丕三丟且, DiscreteVector2 下与与丐且下丞且丞) { }

	internal Vector2 丄七丟不丁丝丘丌三() { }

	public static bool 丑丁三丟世丑与一上(DiscreteVector2 丈一丑上丐丕三丟且, DiscreteVector2 下与与丐且下丞且丞) { }

	public bool 专下丅丝三七丐丆专(DiscreteVector2 丑丙与与万不世丈三) { }

	public static DiscreteVector2 丞专不丁丈丈且专丅(DiscreteVector2 丝专与丒东世丟七上, DiscreteVector2 丕丅下丛丑万丆与丗) { }

}
