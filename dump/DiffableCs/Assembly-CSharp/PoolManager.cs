//Type is in global namespace

internal class PoolManager : MonoBehaviour
{
	public class PoolEntry
	{
		public string poolName; //Field offset: 0x10
		public GameObject weakPrefab; //Field offset: 0x18
		public GameObject strongPrefab; //Field offset: 0x20
		public int count; //Field offset: 0x28
		public bool reusable; //Field offset: 0x2C

		public PoolEntry() { }

	}

	public class 东东丒丑丘丗丟万丟
	{
		public GameObject 东丂东下丂与下丂与; //Field offset: 0x10
		public bool 丅丗丑世丕且业下丐; //Field offset: 0x18
		public bool 上东丈丕丅丞七丄丘; //Field offset: 0x19
		public int 丅丅丈丝丘丐丙丟丅; //Field offset: 0x1C

		public 东东丒丑丘丗丟万丟() { }

	}

	internal static PoolManager 三丄丌丛丏丅与丗丏; //Field offset: 0x0
	[SerializeField]
	private List<PoolEntry> records; //Field offset: 0x20
	private Dictionary<String, List`1<东东丒丑丘丗丟万丟>> 万专丒七丂与与丈三; //Field offset: 0x28
	private bool 七丈丌丘与丁七丅业; //Field offset: 0x30

	public PoolManager() { }

	private void Awake() { }

	private void OnDestroy() { }

	private 东东丒丑丘丗丟万丟 一一丟丁七丏丙丙丐(string 丛丒业丑丝一业业与) { }

	private void 丁且东丙丗丛万丄丌() { }

	internal List<东东丒丑丘丗丟万丟> 丗丄丂一三丛丌丂丆(string 丛丒业丑丝一业业与) { }

	internal void 且丒丗丆专业上东丟(string 丛丒业丑丝一业业与, GameObject 东丂东下丂与下丂与) { }

	internal GameObject 世丄丗丑世丅专世丁(string 丛丒业丑丝一业业与, Transform 丁业丄丂下丟丙丂丘) { }

	internal T 世丄丗丑世丅专世丁(string 丛丒业丑丝一业业与, Transform 丁业丄丂下丟丙丂丘) { }

	private void 丙丞丝丄丆一一丐下(ref Dictionary<String, List`1<东东丒丑丘丗丟万丟>>& 丑一七丟丑与且一三, ref List<PoolEntry>& 丗丐丘且业丞专丏东) { }

}
