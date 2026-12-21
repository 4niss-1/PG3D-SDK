namespace UnityStandardAssets.SceneUtils;

public class ParticleSceneControls : MonoBehaviour
{
	internal class DemoParticleSystem
	{
		public 丁世业丂与丟丒丂丈 align; //Field offset: 0x10
		public int camOffset; //Field offset: 0x14
		public string instructionText; //Field offset: 0x18
		public int maxCount; //Field offset: 0x20
		public float minDist; //Field offset: 0x24
		public 丙专下万东丝丙不万 mode; //Field offset: 0x28
		public Transform transform; //Field offset: 0x30

		public DemoParticleSystem() { }

	}

	internal class DemoParticleSystemList
	{
		public DemoParticleSystem[] items; //Field offset: 0x10

		public DemoParticleSystemList() { }

	}

	internal enum 丁世业丂与丟丒丂丈 : int
	{
		Normal = 0,
		Up = 1,
	}

	internal enum 丙专下万东丝丙不万 : int
	{
		Activate = 0,
		Instantiate = 1,
		Trail = 2,
	}

	private static int 丂丌丟且丝丒丈丑丘; //Field offset: 0x0
	private static DemoParticleSystem 丒丄与丙七丏丗丄丐; //Field offset: 0x8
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
	private ParticleSystemMultiplier 丒丌业丑丐一七丒丑; //Field offset: 0x70
	private List<Transform> 丏丗丁丐丟东丞丐丅; //Field offset: 0x78
	private Transform 丆下丁丙一丂丙丄丗; //Field offset: 0x80
	private Vector3 且丄丅七丈丄丕丒丑; //Field offset: 0x88
	private Vector3 专丞丙丝丞下丁七丝; //Field offset: 0x94

	public ParticleSceneControls() { }

	private void Awake() { }

	public void Next() { }

	private void OnDisable() { }

	private void Update() { }

	private void 一丆丛丞丑世与丂下(int 一丌万丈丝丗不丕丞) { }

	private bool 七丏与下专丟下丘丐() { }

	private void 丐且丗丈丕专一且丗() { }

	private void 丘丗专丅上业丙丒与() { }

}
