//Type is in global namespace

internal class PortalChainManager : MonoBehaviour
{
	internal enum 丆上丗下丘丙专丗七
	{
		DefaultPortal = 0,
		LikeInPortal2 = 1,
		RubyPortal = 2,
	}

	internal static PortalChainManager 丆丐丗丘与丒丟丛万; //Field offset: 0x0
	private Dictionary<丆上丗下丘丙专丗七, List<Portal>> 三丞丘丆且丞上万三; //Field offset: 0x20
	private Dictionary<int, Dictionary<丆上丗下丘丙专丗七, List<Portal>>> 丟万业丐业丟丌不丗; //Field offset: 0x28
	internal int 丈不与与丕丆丆七东; //Field offset: 0x30
	private int 七七三丛丑丘丛丆丝; //Field offset: 0x34
	public float radiusImpulse; //Field offset: 0x38
	public float impulceForce; //Field offset: 0x3C

	private int 丏丐三丁丞下一三丂
	{
		 get { } //Length: 29
	}

	public PortalChainManager() { }

	private void Awake() { }

	public void InstantiateMyPlayerPortals(丆上丗下丘丙专丗七 丆丞丐丁世丆丈一丈) { }

	private void OnDestroy() { }

	public void SetEnemyPortal(int 丁丟丗一丁下丟不七, int 下丒丄丟丑与丅丆丗, Vector3 丘丘丒下且七下丄丁, Quaternion 万世丅东业且丅下丅, 丆上丗下丘丙专丗七 丆丞丐丁世丆丈一丈 = 0, bool 丛丗三世三丗不世丙 = false) { }

	public void TrySetPortal(丆上丗下丘丙专丗七 丆丞丐丁世丆丈一丈, Vector3 丘丘丒下且七下丄丁, Vector3 丄业丗万丈与与丐七, GameObject 丐一丞丈下丙世丁东, Vector3 专丞丞东丗丒丛世世, Gradient 丄丁世丈丕不丘丏丄, Rocket 上一三丙丑丏丆与丅) { }

	public void UnsetEnemyPortal(int 丁丟丗一丁下丟不七, int 下丒丄丟丑与丅丆丗, 丆上丗下丘丙专丗七 丆丞丐丁世丆丈一丈) { }

	private bool 万丆世三专丝东丌丟(Vector3 丘丘丒下且七下丄丁, Vector3 丄业丗万丈与与丐七, GameObject 丐一丞丈下丙世丁东, Vector3 专丞丞东丗丒丛世世) { }

	internal bool 三业上丟世一三东丘(Vector3 丟上不丑丗与丙丛丑, Vector3 丒丕丑丌且丐三东丛, float 不丌世下丑丄丟万东) { }

	private int 丌万上丆丝业东丅丆() { }

	private List<Portal> 丙且丙丑丒万东业丄(丆上丗下丘丙专丗七 丆丞丐丁世丆丈一丈, bool 上业丆丌丑丏丙丆丅) { }

}
