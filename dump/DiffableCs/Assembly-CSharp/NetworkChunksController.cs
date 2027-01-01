//Type is in global namespace

public class NetworkChunksController : MonoBehaviour
{
	internal static NetworkChunksController 丆丐丗丘与丒丟丛万; //Field offset: 0x0
	public int chunksWidth; //Field offset: 0x20
	public int chunksHeight; //Field offset: 0x24
	public float chunkSizeX; //Field offset: 0x28
	public float chunkSizeY; //Field offset: 0x2C
	private List<int> 丏丙丗丄丄丘丞丐丑; //Field offset: 0x30

	public NetworkChunksController() { }

	private void Awake() { }

	public bool CheckChunkVisibility(int 七上丗丂且丑丕不下, int 丙丐丆丞丈丛与丅丂, int 丟专丌丝专世上不丆) { }

	public int GetChunkByPosition(Vector3 丘丘丒下且七下丄丁) { }

	public List<int> GetNeighbourChunks(int 丐不下下丟丙七丌一, int 丟专丌丝专世上不丆) { }

}
