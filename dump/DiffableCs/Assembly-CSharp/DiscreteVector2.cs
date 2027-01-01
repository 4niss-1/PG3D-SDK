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
		 get { } //Length: 101
	}

	internal HexPosition HexPosition
	{
		 get { } //Length: 161
	}

	internal int X
	{
		 get { } //Length: 3
	}

	internal int Y
	{
		 get { } //Length: 4
	}

	internal DiscreteVector2(int 丈丘专丁丒万丄丒丝, int 专丝丌不丞丁丕上丂) { }

	internal DiscreteVector2(Vector3 上丕与丘丏一三丗东) { }

	internal DiscreteVector2(Vector2 丏丄丄丁万丅万丕丆) { }

	public override bool Equals(object 丛且丈丕丅上下世不) { }

	internal HexCoords get_HexCoords() { }

	internal HexPosition get_HexPosition() { }

	internal int get_X() { }

	internal int get_Y() { }

	public override int GetHashCode() { }

	public override string ToString() { }

	internal Vector2 丌丘丂丟丘丑丗东丁() { }

	public bool 专万东丛丁丘丆与丄(DiscreteVector2 丆丘丒丘与丝丗丗万) { }

	public static bool 且丂丁不丁东万丑丞(DiscreteVector2 丆丙东丁不专丝东丆, DiscreteVector2 业丑万一与丞丂丌丂) { }

	public static DiscreteVector2 且丗且东上丐丈下且(DiscreteVector2 丁世丟丏专下丆丈丏, DiscreteVector2 丈且与丒丝丏丝丕丕) { }

	public static bool 丝业丏丒下丞丅不丈(DiscreteVector2 丆丙东丁不专丝东丆, DiscreteVector2 业丑万一与丞丂丌丂) { }

}
