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

		internal SidePiece 丗丑丗丌丅下丕丟且(SidePieceInfo sideInfo) { }

	}

	private struct SidePieceInfo
	{
		public SidePiece side; //Field offset: 0x0
		public HexCoords hex; //Field offset: 0x8

	}

	[CompilerGenerated]
	private sealed class 丄不与专上丅丙丙丟
	{
		public HexCoords coords; //Field offset: 0x10

		public 丄不与专上丅丙丙丟() { }

		internal bool 丙一丌不丝丄且丈丟(HexPosition tile) { }

	}

	[CompilerGenerated]
	private sealed class 丅丈上丒丕丞丐丕且
	{
		public HexPosition tile; //Field offset: 0x10
		public HexChunk <>4__this; //Field offset: 0x18

		public 丅丈上丒丕丞丐丕且() { }

		internal Vector3 丆下丌不三丒丕丛且(Vector3 vert) { }

		internal bool 万丛三与丕丙与丏丌(SidePieceInfo sideInfo) { }

	}

	[CompilerGenerated]
	private sealed class 万丛丕丟万丘专七业
	{
		public HexCoords tile; //Field offset: 0x10
		public int sideIndex; //Field offset: 0x18

		public 万丛丕丟万丘专七业() { }

		internal bool 上丘七丟丅丅丐丂世(SidePieceInfo sidePieceInfo) { }

		internal bool 丝不且丑丂万上丟且(SidePieceInfo sidePieceInfo) { }

	}

	[CompilerGenerated]
	private sealed class 专丝丐丐上三丘丏丟
	{
		public int startingTriIndex; //Field offset: 0x10

		public 专丝丐丐上三丘丏丟() { }

		internal int 上丞丘丏专丟丄不丕(int index) { }

	}

	[HideInInspector]
	public HexCoords upperBounds; //Field offset: 0x20
	[HideInInspector]
	public HexCoords lowerBounds; //Field offset: 0x28
	[HideInInspector]
	[SerializeField]
	private float tileDiameter; //Field offset: 0x30
	private MeshFilter 东丄业丘丁丁丒业东; //Field offset: 0x38
	private MeshCollider 丐丝丂丏丁丟丆且丈; //Field offset: 0x40
	[HideInInspector]
	[SerializeField]
	private List<SidePieceInfo> sidePieces; //Field offset: 0x48
	[HideInInspector]
	[SerializeField]
	private List<HexPosition> tiles; //Field offset: 0x50
	[CompilerGenerated]
	private bool <丗丘丘丘业丗三丘七>k__BackingField; //Field offset: 0x58

	public MeshFilter 一丆丏丛一丁丑丕丞
	{
		 get { } //Length: 141
	}

	public IList<HexPosition> 下丕丆专丗丆下丈丛
	{
		 get { } //Length: 5
	}

	public Material 不专一且丞一七丙下
	{
		 get { } //Length: 77
		 set { } //Length: 93
	}

	public bool 丕丝与丙丛丁丘丆七
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public float 丙丂世丛不三丏丕丑
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	public MeshCollider 丛丝丌丕不丟下不丐
	{
		 get { } //Length: 141
	}

	public HexChunk() { }

	public void GenerateMesh(GameObject 丒丘丘不一丌业丁丑) { }

	[CompilerGenerated]
	public bool get_Dirty() { }

	public Material get_Material() { }

	public MeshCollider get_MeshCollider() { }

	public MeshFilter get_MeshFilter() { }

	public float get_TileDiameter() { }

	public IList<HexPosition> get_Tiles() { }

	public void set_Material(Material 丁丗世下七丒丑丏丒) { }

	public void set_TileDiameter(float 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	private void 丑丛丄业上上丑三丐(bool 丁丗世下七丒丑丏丒) { }

	internal void 丒丅专丞丑丏丘丕七(HexCoords 丏丁业万丅且丞丒丞, HexCoords 丈且丈上丈丆丒丐丐, float 丁丞丆丐丑不下丑世) { }

	internal void 丗丛丂丙不丂丆下丁() { }

	internal void 丗丝世丘丝丞三丂丅(HexCoords 不东丕七下丐丑世丄) { }

	internal void 丛丞三丏业丌丟丆丛(HexPosition 丘丘丒下且七下丄丁) { }

	internal void 东丗东丐业且上丐七(HexCoords 丏丁业万丅且丞丒丞, HexCoords 丈且丈上丈丆丒丐丐) { }

}
