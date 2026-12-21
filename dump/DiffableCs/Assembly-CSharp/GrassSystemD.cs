//Type is in global namespace

public class GrassSystemD : MonoBehaviour
{
	internal class Node
	{
		public bool active; //Field offset: 0x10
		public Vector2 id; //Field offset: 0x14
		public Vector2 pos; //Field offset: 0x1C
		public List<Int32> Ids; //Field offset: 0x28
		public Vector3[] grassPoses; //Field offset: 0x30
		public Vector3[] grassUp; //Field offset: 0x38

		public int grassCount
		{
			 get { } //Length: 26
		}

		public Node() { }

		public int get_grassCount() { }

	}

	[SerializeField]
	private string TerrainName; //Field offset: 0x20
	[SerializeField]
	private Texture2D terrainTex; //Field offset: 0x28
	[SerializeField]
	private GameObject grassObj; //Field offset: 0x30
	public bool rotate; //Field offset: 0x38
	public bool RandomRotation; //Field offset: 0x39
	[SerializeField]
	private List<CustomLod> grassPull; //Field offset: 0x40
	private List<Boolean> 丗丐世丌丅丈丒万丁; //Field offset: 0x48
	[SerializeField]
	private int pullSize; //Field offset: 0x50
	[SerializeField]
	private int startPullSize; //Field offset: 0x54
	[SerializeField]
	private int maxPullSize; //Field offset: 0x58
	[SerializeField]
	private Transform player; //Field offset: 0x60
	[HideInInspector]
	[SerializeField]
	private Node[] nodes; //Field offset: 0x68
	[SerializeField]
	private Node[] adjacentNodes; //Field offset: 0x70
	private Node[] 丄且七丗丆三与万业; //Field offset: 0x78
	[Header("width of node in meters")]
	[SerializeField]
	private float width; //Field offset: 0x80
	[Header("width and heigth of grid")]
	[SerializeField]
	private int gridWidth; //Field offset: 0x84
	[SerializeField]
	private int grassDensity; //Field offset: 0x88
	[SerializeField]
	private int X; //Field offset: 0x8C
	[SerializeField]
	private int Y; //Field offset: 0x90
	[SerializeField]
	private Vector2 minPos; //Field offset: 0x94
	[SerializeField]
	private Vector2 maxPos; //Field offset: 0x9C
	private Vector3 丟丛丂丁丄专东丞丐; //Field offset: 0xA4
	private bool 万丏丆下丕下丄丏丘; //Field offset: 0xB0
	[SerializeField]
	private float cullingDistance; //Field offset: 0xB4
	private int 丈丌七丗世且丟专世; //Field offset: 0xB8
	private int 丕丗丏丞且丕东丈丈; //Field offset: 0xBC
	private float 丅丈万世丗丛丑下丘; //Field offset: 0xC0
	private Vector3 与丞丙下丌丘丗下丌; //Field offset: 0xC4
	[SerializeField]
	private float trashHold; //Field offset: 0xD0
	[SerializeField]
	private bool debug; //Field offset: 0xD4

	private bool 丗丕丒丕上丕三上上
	{
		private get { } //Length: 494
	}

	public GrassSystemD() { }

	private void OnDrawGizmos() { }

	private void Start() { }

	private void Update() { }

	private void 丁专东丙丐丂专且丅() { }

	private void 七丕业丕丘丟下业下() { }

	private bool 万丟丌丂丂一丅丈丒(int 且三业与丅一丐丒丝, int 丞丘丞丒丅三三丞丅) { }

	private void 三丅丆业与丕丛万丙() { }

	private int 下不丅丌丈丑一下与(int 且三业与丅一丐丒丝, int 丞丘丞丒丅三三丞丅) { }

	private void 丐丛丐丗万三业七丁() { }

	private bool 丒下且丅专一丗丄与() { }

	private void 业丞七丆专丒七丘丙() { }

	private void 东丆丞三业不三丟下(Node 丟丘丙丙丗丌丗与丞) { }

	private void 丝丂与丘丕丝丝一丞(Node 丟丘丙丙丗丌丗与丞) { }

}
