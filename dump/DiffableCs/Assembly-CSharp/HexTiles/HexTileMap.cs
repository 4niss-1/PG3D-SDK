namespace HexTiles;

[SelectionBase]
public class HexTileMap : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<HexChunk, IEnumerable`1<HexTileData>> <>9__23_0; //Field offset: 0x8
		public static Func<HexPosition, HexCoords> <>9__58_1; //Field offset: 0x10
		public static Action<GameObject> <>9__60_0; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal HexCoords 上三丌丝丌丈万丄丙(HexPosition pos) { }

		internal IEnumerable<HexTileData> 丒丟丁丅丆丙不且丕(HexChunk chunk) { }

		internal void 业且丗丈且专丑丁万(GameObject child) { }

	}

	[CompilerGenerated]
	private sealed class 七丝东且不上丌不丏
	{
		public HexCoords coords; //Field offset: 0x10

		public 七丝东且不上丌不丏() { }

		internal bool 丞丙世丈东丝丛丆且(HexTileData t) { }

	}

	internal enum 万丁世丌丛丈丌业丗 : int
	{
		Axial = 0,
		OffsetOddQ = 1,
		WorldSpacePosition = 2,
	}

	[CompilerGenerated]
	private sealed class 丘丂丑七丗丘丞丁丄
	{
		public HexCoords coordinates; //Field offset: 0x10
		public Material material; //Field offset: 0x18

		public 丘丂丑七丗丘丞丁丄() { }

		internal bool 与丛丟丗世丑丌丏丈(HexChunk c) { }

		internal bool 业七丛丞与世丞丆丕(HexChunk c) { }

	}

	[CompilerGenerated]
	private sealed class 丙丗丌东丟丒且专且
	{
		public HexChunk chunk; //Field offset: 0x10

		public 丙丗丌东丟丒且专且() { }

		internal HexTileData 丕丒丟丈且丂丟丏丂(HexPosition tile) { }

	}

	[CompilerGenerated]
	private sealed class 丙丕丐万世丆丞丟一
	{
		public HexCoords coordinates; //Field offset: 0x10
		public Func<HexPosition, Boolean> <>9__1; //Field offset: 0x18

		public 丙丕丐万世丆丞丟一() { }

		internal bool 丗丆世丌丆丄世丑与(HexPosition tile) { }

		internal bool 业丝丝上三丟万丙丆(HexChunk c) { }

	}

	[CompilerGenerated]
	private sealed class 丙丛与丛东丘丕丝七
	{
		public HexCoords position; //Field offset: 0x10

		public 丙丛与丛东丘丕丝七() { }

		internal bool 丑业七业丁上丐且丂(HexChunk c) { }

	}

	[CompilerGenerated]
	private sealed class 丝丒下丕丅七丁丐丞
	{
		public HexTileMap <>4__this; //Field offset: 0x10
		public Vector3 position; //Field offset: 0x18

		public 丝丒下丕丅七丁丐丞() { }

		internal Vector4 七丝丟世丁丐三丑丝(Vector3 v) { }

	}

	[FormerlySerializedAs("hexWidth")]
	public float tileDiameter; //Field offset: 0x20
	[SerializeField]
	private bool drawHexPositionGizmos; //Field offset: 0x24
	[SerializeField]
	private int chunkSize; //Field offset: 0x28
	[SerializeField]
	private GameObject _tilePrefab; //Field offset: 0x30
	[SerializeField]
	private bool drawWireframeWhenSelected; //Field offset: 0x38
	[CompilerGenerated]
	private 万丁世丌丛丈丌业丗 <丗丄丄丛丒七丁专丕>k__BackingField; //Field offset: 0x3C
	private IList<HexChunk> 三且丗丆丐丞丏丂上; //Field offset: 0x40
	[SerializeField]
	private Material currentMaterial; //Field offset: 0x48
	private HexCoords 且三丘丌世丆丛万业; //Field offset: 0x50
	[CompilerGenerated]
	private IEnumerable<HexPosition> <丄丐七且三丕丁专丌>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private IEnumerable<HexPosition> <丂万专下业万丒一一>k__BackingField; //Field offset: 0x60

	public bool 七下丛世丒丛丐丏丝
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public 万丁世丌丛丈丌业丗 丅丞丅丅丕丄东上三
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public GameObject 丈丂丏丅世丅世丕专
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public Material 三东丙下专上丌丒下
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public IEnumerable<HexPosition> 不丞丑丄上丒丙丟丟
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	private IList<HexChunk> 丒且且且丆下下专三
	{
		private get { } //Length: 436
	}

	public int 专三与丏丂丌丏丛丟
	{
		 get { } //Length: 6
		 set { } //Length: 127
	}

	public IEnumerable<HexPosition> 专丟丗丅丛丗业世丙
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public bool 丗丝七下不专丟丐丁
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public HexCoords 世不世丛丝一下丁万
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	private IEnumerable<HexTileData> 丝丐丑丁下世丈东丗
	{
		private get { } //Length: 288
	}

	public HexTileMap() { }

	public void ClearAllTiles() { }

	public void ClearChunkCache() { }

	public bool ContainsTile(HexCoords 专业丄业东丆丞丘丏) { }

	public 丗丆丞丕丝与业世丒 CreateAndAddTile(HexPosition 七万丁丞丒丒丘丛万, Material 丏与丆丁世一丅丂丌) { }

	public HexChunk FindChunkForCoordinates(HexCoords 与丟丝万丁且七丆下) { }

	public HexChunk FindChunkForCoordinatesAndMaterial(HexCoords 与丟丝万丁且七丆下, Material 丏与丆丁世一丅丂丌) { }

	public int get_ChunkSize() { }

	public Material get_CurrentMaterial() { }

	public bool get_DrawHexPositionHandles() { }

	public bool get_DrawWireframeWhenSelected() { }

	[CompilerGenerated]
	public 万丁世丌丛丈丌业丗 get_HexPositionHandleFormat() { }

	[CompilerGenerated]
	public IEnumerable<HexPosition> get_HighlightedTiles() { }

	[CompilerGenerated]
	public IEnumerable<HexPosition> get_NextTilePositions() { }

	public HexCoords get_SelectedTile() { }

	public GameObject get_TilePrefab() { }

	public IEnumerable<HexTileData> GetAllTiles() { }

	public Vector3 HexPositionToWorldPosition(HexPosition 七万丁丞丒丒丘丛万) { }

	private void OnDrawGizmosSelected() { }

	public Vector3 QuantizePositionToHexGrid(Vector3 七丛丒丐东东丅不不) { }

	public HexCoords QuantizeVector3ToHexCoords(Vector3 七丛丒丐东东丅不不) { }

	public IEnumerable<丗丆丞丕丝与业世丒> RegenerateAllTiles() { }

	public 丗丆丞丕丝与业世丒 ReplaceMaterialOnTile(HexCoords 专业丄业东丆丞丘丏, Material 丏与丆丁世一丅丂丌) { }

	public void set_ChunkSize(int 丒丂丐丘丂三丅丐丕) { }

	public void set_CurrentMaterial(Material 丒丂丐丘丂三丅丐丕) { }

	public void set_DrawHexPositionHandles(bool 丒丂丐丘丂三丅丐丕) { }

	public void set_DrawWireframeWhenSelected(bool 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	public void set_HexPositionHandleFormat(万丁世丌丛丈丌业丗 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	public void set_HighlightedTiles(IEnumerable<HexPosition> 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	public void set_NextTilePositions(IEnumerable<HexPosition> 丒丂丐丘丂三丅丐丕) { }

	public void set_SelectedTile(HexCoords 丒丂丐丘丂三丅丐丕) { }

	public void set_TilePrefab(GameObject 丒丂丐丘丂三丅丐丕) { }

	public bool TryGetTile(HexCoords 专业丄业东丆丞丘丏, out HexTileData 业丑丞世丝丟丞丂丕) { }

	public bool TryRemovingTile(HexCoords 七万丁丞丒丒丘丛万) { }

	public bool UpdateTileChunks() { }

	private void 丁丘上丝丆且且丄丆(HexCoords 七万丁丞丒丒丘丛万, HexChunk 丒一丆专万丒丆丆丛) { }

	private IEnumerable<HexTileData> 丄丅丈业丁丌与上三() { }

	private GameObject 丄丏丁丕世与丆世世(HexPosition 七万丁丞丒丒丘丛万) { }

	[CompilerGenerated]
	private 丗丆丞丕丝与业世丒 万丌上丂丆丒丄丏七(HexTileData 丛丅东丁丘下丄三三) { }

	private HexTileData 上丈丏丛丗丌丌丙丟(HexCoords 丟三丟丒丁世丈七丈) { }

	private void 不丘三丝万上丐丕丁(Vector3 七万丁丞丒丒丘丛万, Color 丌丆丗丙专丄东与丕) { }

	private HexChunk 与上丅丝丗丛丗世丗(HexCoords 与丟丝万丁且七丆下, Material 丏与丆丁世一丅丂丌) { }

	private static int 丑丞三万丌世丞丌万(int 丕丑专丄丑丈不一丗, int 七丛丘与丒丅丑丕丞) { }

	private HexChunk 丒万且丟丕丅丅丅丙(HexCoords 丘丆丙丅丝丙专丙丂, HexCoords 三丛下上上专一丆丆, Material 丏与丆丁世一丅丂丌) { }

	private IList<HexChunk> 丞丈丂且丄丌且丂万() { }

}
