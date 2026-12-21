namespace HexTiles;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer), typeof(MeshCollider))]
public class HexChunk : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<SidePieceInfo, SidePiece> <>9__25_1; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal SidePiece 上丙丂不丛下丐东丟(SidePieceInfo sideInfo) { }

	}

	private struct SidePieceInfo
	{
		public SidePiece side; //Field offset: 0x0
		public HexCoords hex; //Field offset: 0x8

	}

	[CompilerGenerated]
	private sealed class 一丏丝丙东七丘上丑
	{
		public int startingTriIndex; //Field offset: 0x10

		public 一丏丝丙东七丘上丑() { }

		internal int 东丕七七业丂丝丒丞(int index) { }

	}

	[CompilerGenerated]
	private sealed class 与万上且丆丒丕丌丄
	{
		public HexCoords tile; //Field offset: 0x10
		public int sideIndex; //Field offset: 0x18

		public 与万上且丆丒丕丌丄() { }

		internal bool 一丁丝丟上丁七与东(SidePieceInfo sidePieceInfo) { }

		internal bool 丗丁下丕丙丘丄丗丈(SidePieceInfo sidePieceInfo) { }

	}

	[CompilerGenerated]
	private sealed class 丒丐世东专丆业丘丛
	{
		public HexPosition tile; //Field offset: 0x10
		public HexChunk <>4__this; //Field offset: 0x18

		public 丒丐世东专丆业丘丛() { }

		internal Vector3 丂丞丅丑七世丒丐且(Vector3 vert) { }

		internal bool 丄丁业丑万丕七丘丗(SidePieceInfo sideInfo) { }

	}

	[CompilerGenerated]
	private sealed class 东丕丕丗丗丑三专与
	{
		public HexCoords coords; //Field offset: 0x10

		public 东丕丕丗丗丑三专与() { }

		internal bool 万丛万丝丘丟丐丟丘(HexPosition tile) { }

	}

	[HideInInspector]
	public HexCoords upperBounds; //Field offset: 0x20
	[HideInInspector]
	public HexCoords lowerBounds; //Field offset: 0x28
	[HideInInspector]
	[SerializeField]
	private float tileDiameter; //Field offset: 0x30
	private MeshFilter 丌丗下丙七世丙丟一; //Field offset: 0x38
	private MeshCollider 东丅丐不丗万丝丛三; //Field offset: 0x40
	[HideInInspector]
	[SerializeField]
	private List<SidePieceInfo> sidePieces; //Field offset: 0x48
	[HideInInspector]
	[SerializeField]
	private List<HexPosition> tiles; //Field offset: 0x50
	[CompilerGenerated]
	private bool <专七世丂下与丌不一>k__BackingField; //Field offset: 0x58

	public private bool 一丄下上业丌丄七丘
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public float 丌丏丒七丗丐不一丟
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	public MeshFilter 与世丑不丅丛一丕丙
	{
		 get { } //Length: 141
	}

	public Material 丙丌丞丛丟丞丘东丅
	{
		 get { } //Length: 77
		 set { } //Length: 93
	}

	public MeshCollider 丛丂丙万且不与丏丌
	{
		 get { } //Length: 141
	}

	public IList<HexPosition> 丝丐丑丁下世丈东丗
	{
		 get { } //Length: 5
	}

	public HexChunk() { }

	public void GenerateMesh(GameObject 丙下丌丈丝上丐丌丈) { }

	[CompilerGenerated]
	public bool get_Dirty() { }

	public Material get_Material() { }

	public MeshCollider get_MeshCollider() { }

	public MeshFilter get_MeshFilter() { }

	public float get_TileDiameter() { }

	public IList<HexPosition> get_Tiles() { }

	public void set_Material(Material 丒丂丐丘丂三丅丐丕) { }

	public void set_TileDiameter(float 丒丂丐丘丂三丅丐丕) { }

	internal void 丈丞丁世万七丑与一(HexCoords 丟三丟丒丁世丈七丈) { }

	internal void 上一丗上丁丙丒业且(HexCoords 丛丅东丁丘下丄三三, HexCoords 丟丏丆专七丄业上三) { }

	[CompilerGenerated]
	private void 与业丙专丗东丐丌丁(bool 丒丂丐丘丂三丅丐丕) { }

	internal void 丒万世与东七丏丙东(HexPosition 七万丁丞丒丒丘丛万) { }

	internal void 专一丛与不丑丈七东() { }

	internal void 世丞专与下丕三世丞(HexCoords 丛丅东丁丘下丄三三, HexCoords 丟丏丆专七丄业上三, float 丗丕丒丏业丐三丗丟) { }

}
