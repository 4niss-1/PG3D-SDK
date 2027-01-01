namespace HexTiles;

[SelectionBase]
public class HexTileMap : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<HexChunk, IEnumerable<HexTileData>> <>9__23_0; //Field offset: 0x8
		public static Func<HexPosition, HexCoords> <>9__58_1; //Field offset: 0x10
		public static Action<GameObject> <>9__60_0; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal void 七丟丈丈丝丁丘专丕(GameObject child) { }

		internal IEnumerable<HexTileData> 丆不下丛丙世三七与(HexChunk chunk) { }

		internal HexCoords 丏万丐一一一丟不与(HexPosition pos) { }

	}

	public enum 丂万丘丟业万丁一丌
	{
		Axial = 0,
		OffsetOddQ = 1,
		WorldSpacePosition = 2,
	}

	[CompilerGenerated]
	private sealed class 丅且上丅上丈丗与丈
	{
		public HexCoords coordinates; //Field offset: 0x10
		public Func<HexPosition, bool> <>9__1; //Field offset: 0x18

		public 丅且上丅上丈丗与丈() { }

		internal bool 丁丝丏一丂丂不丈丒(HexPosition tile) { }

		internal bool 丂与世丐专三丏丝专(HexChunk c) { }

	}

	[CompilerGenerated]
	private sealed class 与且丅丙丂丏丅丒业
	{
		public HexCoords position; //Field offset: 0x10

		public 与且丅丙丂丏丅丒业() { }

		internal bool 三业三三丗丐丄丝且(HexChunk c) { }

	}

	[CompilerGenerated]
	private sealed class 丕丗丐丈专丂三东丘
	{
		public HexCoords coordinates; //Field offset: 0x10
		public Material material; //Field offset: 0x18

		public 丕丗丐丈专丂三东丘() { }

		internal bool 丄丙丏上与世一下丄(HexChunk c) { }

		internal bool 万丗丕七丏丂不丕丒(HexChunk c) { }

	}

	[CompilerGenerated]
	private sealed class 丘丂丛丛丗下丄丁丈
	{
		public HexTileMap <>4__this; //Field offset: 0x10
		public Vector3 position; //Field offset: 0x18

		public 丘丂丛丛丗下丄丁丈() { }

		internal Vector4 不专且丌丐丈专丅丅(Vector3 v) { }

	}

	[CompilerGenerated]
	private sealed class 业丐丌丘下丝丟不丝
	{
		public HexCoords coords; //Field offset: 0x10

		public 业丐丌丘下丝丟不丝() { }

		internal bool 上万丙丞不丄丝丐丒(HexTileData t) { }

	}

	[CompilerGenerated]
	private sealed class 丝丒丗丆一东丄万丁
	{
		public HexChunk chunk; //Field offset: 0x10

		public 丝丒丗丆一东丄万丁() { }

		internal HexTileData 丑且丆业专丝下丛丞(HexPosition tile) { }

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
	private 丂万丘丟业万丁一丌 <丆一三下专丞丁丝丆>k__BackingField; //Field offset: 0x3C
	private IList<HexChunk> 丛万专丙丟丗世丝业; //Field offset: 0x40
	[SerializeField]
	private Material currentMaterial; //Field offset: 0x48
	private HexCoords 下与丆丏世不专东丈; //Field offset: 0x50
	[CompilerGenerated]
	private IEnumerable<HexPosition> <丕丄下丏丘丞丏丑且>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private IEnumerable<HexPosition> <丘丁丛丌专丐丏丄丅>k__BackingField; //Field offset: 0x60

	private IList<HexChunk> 一不丅丄一丞丁丒丟
	{
		 get { } //Length: 436
	}

	public IEnumerable<HexPosition> 丁丆且万丘七丏丅世
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Material 丆丗世东丈三丈丞丆
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public IEnumerable<HexPosition> 万下且七丛三不丄三
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public GameObject 丈丛七且丈丞丝与丞
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	private IEnumerable<HexTileData> 下丕丆专丗丆下丈丛
	{
		 get { } //Length: 288
	}

	public bool 且三丏下丟业丈丑丘
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public 丂万丘丟业万丁一丌 丙丛丈丌丂丟丑丞丞
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public int 丙丟世与业丁万与丗
	{
		 get { } //Length: 6
		 set { } //Length: 127
	}

	public bool 丞丂丗丅丟丆丄三丂
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public HexCoords 丞不丌不丝丐丈丐专
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public HexTileMap() { }

	public void ClearAllTiles() { }

	public void ClearChunkCache() { }

	public bool ContainsTile(HexCoords 且一与万万丆丝丏丘) { }

	public 丏丐丒丘三上上业丌 CreateAndAddTile(HexPosition 丘丘丒下且七下丄丁, Material 丗一丗世丟三丟丘业) { }

	public HexChunk FindChunkForCoordinates(HexCoords 丕丌丈下丅丆丛世丕) { }

	public HexChunk FindChunkForCoordinatesAndMaterial(HexCoords 丕丌丈下丅丆丛世丕, Material 丗一丗世丟三丟丘业) { }

	public int get_ChunkSize() { }

	public Material get_CurrentMaterial() { }

	public bool get_DrawHexPositionHandles() { }

	public bool get_DrawWireframeWhenSelected() { }

	[CompilerGenerated]
	public 丂万丘丟业万丁一丌 get_HexPositionHandleFormat() { }

	[CompilerGenerated]
	public IEnumerable<HexPosition> get_HighlightedTiles() { }

	[CompilerGenerated]
	public IEnumerable<HexPosition> get_NextTilePositions() { }

	public HexCoords get_SelectedTile() { }

	public GameObject get_TilePrefab() { }

	public IEnumerable<HexTileData> GetAllTiles() { }

	public Vector3 HexPositionToWorldPosition(HexPosition 丘丘丒下且七下丄丁) { }

	private void OnDrawGizmosSelected() { }

	public Vector3 QuantizePositionToHexGrid(Vector3 专丅丆丝丁丐丌丄丛) { }

	public HexCoords QuantizeVector3ToHexCoords(Vector3 专丅丆丝丁丐丌丄丛) { }

	public IEnumerable<丏丐丒丘三上上业丌> RegenerateAllTiles() { }

	public 丏丐丒丘三上上业丌 ReplaceMaterialOnTile(HexCoords 且一与万万丆丝丏丘, Material 丗一丗世丟三丟丘业) { }

	public void set_ChunkSize(int 丁丗世下七丒丑丏丒) { }

	public void set_CurrentMaterial(Material 丁丗世下七丒丑丏丒) { }

	public void set_DrawHexPositionHandles(bool 丁丗世下七丒丑丏丒) { }

	public void set_DrawWireframeWhenSelected(bool 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	public void set_HexPositionHandleFormat(丂万丘丟业万丁一丌 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	public void set_HighlightedTiles(IEnumerable<HexPosition> 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	public void set_NextTilePositions(IEnumerable<HexPosition> 丁丗世下七丒丑丏丒) { }

	public void set_SelectedTile(HexCoords 丁丗世下七丒丑丏丒) { }

	public void set_TilePrefab(GameObject 丁丗世下七丒丑丏丒) { }

	public bool TryGetTile(HexCoords 且一与万万丆丝丏丘, out HexTileData 七上业丄丙七三丏下) { }

	public bool TryRemovingTile(HexCoords 丘丘丒下且七下丄丁) { }

	public bool UpdateTileChunks() { }

	[CompilerGenerated]
	private 丏丐丒丘三上上业丌 丅丒七上且三下丒东(HexTileData 丏丁业万丅且丞丒丞) { }

	private void 丆丑丟万丁上丂丁一(Vector3 丘丘丒下且七下丄丁, Color 一丁专丄丑专丄七丐) { }

	private IEnumerable<HexTileData> 丈丅不万丕丅丑丅丈() { }

	private void 三丅丞丅丕不丕丏丐(HexCoords 丘丘丒下且七下丄丁, HexChunk 丝下下业万专下丁丐) { }

	private HexTileData 丌世丟丗世丁丛丙丁(HexCoords 不东丕七下丐丑世丄) { }

	private GameObject 不丛七丐一上专丙丟(HexPosition 丘丘丒下且七下丄丁) { }

	private static int 与丘丂丑丑丏丙丞丗(int 且不丙不上丒丛丁丂, int 七丕丛丙丞丛丁丏丒) { }

	private HexChunk 与业丛丏下三丘东丌(HexCoords 丕丌丈下丅丆丛世丕, Material 丗一丗世丟三丟丘业) { }

	private HexChunk 与丝丑丘万丏一丂不(HexCoords 东丒丁一万丄东丅三, HexCoords 丏丐丁且东七丏丆丂, Material 丗一丗世丟三丟丘业) { }

	private IList<HexChunk> 丏世专丄丙丌丑业丞() { }

}
