//Type is in global namespace

[AddComponentMenu("Tasharen/Merge Meshes")]
public class MergeMeshes : MonoBehaviour
{
	public enum 上三丙与丌丙丑丅业
	{
		DisableRenderers = 0,
		DestroyRenderers = 1,
		DisableGameObjects = 2,
		DestroyGameObjects = 3,
	}

	public Material material; //Field offset: 0x20
	public 上三丙与丌丙丑丅业 afterMerging; //Field offset: 0x28
	private string 丗专丈专七丅丈丒丘; //Field offset: 0x30
	private Transform 丑上丁丞专丏下丘丝; //Field offset: 0x38
	private Mesh 三丑丏丈丆东丕三专; //Field offset: 0x40
	private MeshFilter 丁丑丟下丐丌万丐丛; //Field offset: 0x48
	private MeshRenderer 业丄丛丌丑丌丅一丙; //Field offset: 0x50
	private List<GameObject> 丒丅丆丕丙世丒不上; //Field offset: 0x58
	private List<Renderer> 丝丛丄丁丆丑丁且丑; //Field offset: 0x60
	private bool 丝丘与丑丗丅丑丛下; //Field offset: 0x68

	public MergeMeshes() { }

	public void Clear() { }

	public void Merge(bool 专丝万丏丏上上丑世) { }

	public void Release() { }

	private void Start() { }

	private void Update() { }

}
