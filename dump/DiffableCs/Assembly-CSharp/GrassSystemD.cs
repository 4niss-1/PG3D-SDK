//Type is in global namespace

public class GrassSystemD : MonoBehaviour
{
	public class Node
	{
		public bool active; //Field offset: 0x10
		public Vector2 id; //Field offset: 0x14
		public Vector2 pos; //Field offset: 0x1C
		public List<int> Ids; //Field offset: 0x28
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
	private List<bool> 与下丝丈世世且丕丗; //Field offset: 0x48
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
	private Node[] 丈一上与丞三世丐丝; //Field offset: 0x78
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
	private Vector3 不世丙丗丞丏业丙世; //Field offset: 0xA4
	private bool 丟一丝三东与丕丑丞; //Field offset: 0xB0
	[SerializeField]
	private float cullingDistance; //Field offset: 0xB4
	private int 东丁丙下丂不丏业丙; //Field offset: 0xB8
	private int 丟丒丕丏丑丄七丛万; //Field offset: 0xBC
	private float 七丏上丈丛业且与丈; //Field offset: 0xC0
	private Vector3 丅三下丈丅丁丝丂丐; //Field offset: 0xC4
	[SerializeField]
	private float trashHold; //Field offset: 0xD0
	[SerializeField]
	private bool debug; //Field offset: 0xD4

	private bool 丂万东丘丈丘丂丗丅
	{
		 get { } //Length: 494
	}

	public GrassSystemD() { }

	private void OnDrawGizmos() { }

	private void Start() { }

	private void Update() { }

	private void 一丏丌丗丝丙丑丆下(Node 丑丄丈丑上丑丏丘世) { }

	private bool 丄丑业丙丏专丘丒丏(int 丈丘专丁丒万丄丒丝, int 专丝丌不丞丁丕上丂) { }

	private void 丅下丂丑东丑业丗丌() { }

	private void 丈丕丅丘丑丛一丏丞() { }

	private void 下且丒丈东丒专丝丙() { }

	private void 丌丘丑丆丕上丕丂丐(Node 丑丄丈丑上丑丏丘世) { }

	private void 丗丄丞丕丐丐丐不丂() { }

	private int 丗丞丁丙丕丂丟与专(int 丈丘专丁丒万丄丒丝, int 专丝丌不丞丁丕上丂) { }

	private void 丝丄丟丁丐丙丕丗丌() { }

	private bool 丟三世万丑丌七七丑() { }

}
