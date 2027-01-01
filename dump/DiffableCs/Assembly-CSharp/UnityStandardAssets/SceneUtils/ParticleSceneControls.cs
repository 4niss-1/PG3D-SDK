namespace UnityStandardAssets.SceneUtils;

public class ParticleSceneControls : MonoBehaviour
{
	public class DemoParticleSystem
	{
		public 世丗丈丁丂丆丅丑丘 align; //Field offset: 0x10
		public int camOffset; //Field offset: 0x14
		public string instructionText; //Field offset: 0x18
		public int maxCount; //Field offset: 0x20
		public float minDist; //Field offset: 0x24
		public 业三丕万东丂丅丑丌 mode; //Field offset: 0x28
		public Transform transform; //Field offset: 0x30

		public DemoParticleSystem() { }

	}

	public class DemoParticleSystemList
	{
		public DemoParticleSystem[] items; //Field offset: 0x10

		public DemoParticleSystemList() { }

	}

	public enum 世丗丈丁丂丆丅丑丘
	{
		Normal = 0,
		Up = 1,
	}

	public enum 业三丕万东丂丅丑丌
	{
		Activate = 0,
		Instantiate = 1,
		Trail = 2,
	}

	private static int 丄丝七丗丛专一专丝; //Field offset: 0x0
	private static DemoParticleSystem 业丙丏与丘丈丑丐丛; //Field offset: 0x8
	public DemoParticleSystemList demoParticles; //Field offset: 0x20
	public float spawnOffset; //Field offset: 0x28
	public float multiply; //Field offset: 0x2C
	public bool clearOnChange; //Field offset: 0x30
	public Text titleText; //Field offset: 0x38
	public Transform sceneCamera; //Field offset: 0x40
	public Text instructionText; //Field offset: 0x48
	public Button previousButton; //Field offset: 0x50
	public Button nextButton; //Field offset: 0x58
	public GraphicRaycaster graphicRaycaster; //Field offset: 0x60
	public EventSystem eventSystem; //Field offset: 0x68
	private ParticleSystemMultiplier 不丈丛且丅丑丅丐丏; //Field offset: 0x70
	private List<Transform> 丕上不下丟丂一且一; //Field offset: 0x78
	private Transform 丟专一丅丑丈万丑丝; //Field offset: 0x80
	private Vector3 丐专丛丝上三丄丌一; //Field offset: 0x88
	private Vector3 丘丗丑上丝丞丑东丏; //Field offset: 0x94

	public ParticleSceneControls() { }

	private void Awake() { }

	public void Next() { }

	private void OnDisable() { }

	private void Update() { }

	private void 丄下专专丐与一丑与() { }

	private void 万丏丂丁丈丏丝丛一(int 专丘丑丙丘三专丟专) { }

	private void 丏丛丌且一丁丟丄丙() { }

	private bool 丞丘东丆丐丙专丆丟() { }

}
