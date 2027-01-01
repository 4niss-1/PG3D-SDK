//Type is in global namespace

[RequireComponent(typeof(MeshFilter))]
public class VertexNoise : MonoBehaviour
{
	public float noiseAmount; //Field offset: 0x20
	public bool X; //Field offset: 0x24
	public bool Y; //Field offset: 0x25
	public bool Z; //Field offset: 0x26
	public float cycleDuration; //Field offset: 0x28
	public AnimationCurve displacementCurve; //Field offset: 0x30
	private Vector3[] 不丞丙丆下丂丁不丗; //Field offset: 0x38
	private Vector3[] 万丁丐与丒丐丄丗丁; //Field offset: 0x40
	private Mesh 丝七丆丐丘丛丞丒丄; //Field offset: 0x48
	private float 东丄丕三七丈三与丐; //Field offset: 0x50

	public VertexNoise() { }

	private void Awake() { }

	private void Update() { }

	private void 丙与丕不丅业世丝丂() { }

}
