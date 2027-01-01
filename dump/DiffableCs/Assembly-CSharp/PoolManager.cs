//Type is in global namespace

internal class PoolManager : MonoBehaviour
{
	internal class PoolEntry
	{
		public string poolName; //Field offset: 0x10
		public GameObject weakPrefab; //Field offset: 0x18
		public GameObject strongPrefab; //Field offset: 0x20
		public int count; //Field offset: 0x28
		public bool reusable; //Field offset: 0x2C

		public PoolEntry() { }

	}

	internal class 专丗丛丛丈丆丁丑丆
	{
		public GameObject 七丙丛丕丘七且丒不; //Field offset: 0x10
		public bool 丘东丙不丌世一丕七; //Field offset: 0x18
		public bool 且丄上一上丏丝丏丞; //Field offset: 0x19
		public int 丌七丑七世世丞一业; //Field offset: 0x1C

		public 专丗丛丛丈丆丁丑丆() { }

	}

	internal static PoolManager 丆丐丗丘与丒丟丛万; //Field offset: 0x0
	[SerializeField]
	private List<PoolEntry> records; //Field offset: 0x20
	private Dictionary<string, List<专丗丛丛丈丆丁丑丆>> 丐丒万下丟丂丁丄与; //Field offset: 0x28
	private bool 丅丌专丙丂丌专业一; //Field offset: 0x30

	public PoolManager() { }

	private void Awake() { }

	private void OnDestroy() { }

	internal void 丁专且丈与丑丘丄不(string 丕丆丆丝不与东世丈, GameObject 七丙丛丕丘七且丒不) { }

	internal List<专丗丛丛丈丆丁丑丆> 丁业世世与丈丅丘万(string 丕丆丆丝不与东世丈) { }

	internal GameObject 丄世三丄且丁业丕业(string 丕丆丆丝不与东世丈, Transform 丛丗丛不丟丟丌世丁) { }

	internal T 丄世三丄且丁业丕业(string 丕丆丆丝不与东世丈, Transform 丛丗丛不丟丟丌世丁) { }

	private 专丗丛丛丈丆丁丑丆 丅丅业东三丅丗一专(string 丕丆丆丝不与东世丈) { }

	private void 上丅丛丄丌一丅丝专(ref Dictionary<string, List<专丗丛丛丈丆丁丑丆>> 丌不丘丅丈丕丕丑丐, ref List<PoolEntry> 丕丗丑一丏丑世丄专) { }

	private void 世丏丌丞丆丟万丏万() { }

}
