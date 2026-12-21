//Type is in global namespace

public class NetworkChunksController : MonoBehaviour
{
	internal static NetworkChunksController 三丄丌丛丏丅与丗丏; //Field offset: 0x0
	public int chunksWidth; //Field offset: 0x20
	public int chunksHeight; //Field offset: 0x24
	public float chunkSizeX; //Field offset: 0x28
	public float chunkSizeY; //Field offset: 0x2C
	private List<Int32> 万丗丗世丌丑与丗丙; //Field offset: 0x30

	public NetworkChunksController() { }

	private void Awake() { }

	public bool CheckChunkVisibility(int 丗丘丕丗丝丅且不丑, int 上丈东一丞丘三一丁, int 丞东世且七万专丆一) { }

	public int GetChunkByPosition(Vector3 七万丁丞丒丒丘丛万) { }

	public List<Int32> GetNeighbourChunks(int 丒不丐丗丞丕丝丞三, int 丞东世且七万专丆一) { }

}
