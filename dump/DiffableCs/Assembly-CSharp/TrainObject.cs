//Type is in global namespace

public class TrainObject : MonoBehaviour
{
	[HideInInspector]
	public float allPathProgress; //Field offset: 0x20
	public float wheelsSpeed; //Field offset: 0x24
	public float[] forwardSpeed; //Field offset: 0x28
	internal float 一下丒东丏丘且丌丘; //Field offset: 0x30
	[HideInInspector]
	public float backwardSpeed; //Field offset: 0x34
	public float accelerationSpeed; //Field offset: 0x38
	public bool isMoving; //Field offset: 0x3C
	public bool movingBackward; //Field offset: 0x3D
	private int 丅丂不专丒三业业七; //Field offset: 0x40
	public float startRotateDist; //Field offset: 0x44
	public PlatformController tramPlatform; //Field offset: 0x48
	public Transform ramPoint; //Field offset: 0x50
	private float 丌丆专一上丏下丂丙; //Field offset: 0x58
	private float 丟专丗七丝与丗丐丞; //Field offset: 0x5C
	public float detectRaduis; //Field offset: 0x60
	public Animation _animation; //Field offset: 0x68
	public AudioClip startMoveSound; //Field offset: 0x70
	public AudioClip stopMoveSound; //Field offset: 0x78
	public AudioClip startAttackSound; //Field offset: 0x80
	public AudioClip attackSound; //Field offset: 0x88
	public GameObject moveSoundGameObject; //Field offset: 0x90
	private AudioSource 与丈丛丆东丐丂丌世; //Field offset: 0x98
	private bool 丌丆专一丙丌丏且一; //Field offset: 0xA0
	internal TrainPathController 丈丕丄万上丗上世丄; //Field offset: 0xA8
	protected float 丝丐专丈与业丑不万; //Field offset: 0xB0
	protected bool 丘上七专丘丗丏丂丐; //Field offset: 0xB4

	public TrainObject() { }

	private void Awake() { }

	public void CorrectProgress(float 丝业丙丁丗丄丕丄丏) { }

	public bool IsMovingBack() { }

	public bool IsMovingForward() { }

	private void LateUpdate() { }

	public void Reset() { }

	public void SetMoving(bool 三万丈丆丕丒丛上丗, bool 万丐万七东丟丄且丂, int 丅丂不专丒三业业七) { }

	public void SetProgress(float 丝业丙丁丗丄丕丄丏) { }

	private void Start() { }

	private void Update() { }

	private void 一下三且丗丒业下丌() { }

	protected virtual void 丄丁东不上一丞东丛() { }

	private void 万丗丕不丛丄丒丝丘() { }

	protected virtual void 丌丑七丙丒业世丝丛(TramPath 业上丘丏丕不下上丆) { }

	protected virtual void 丗下专丟丅丘丑与下(TramPath 业上丘丏丕不下上丆) { }

	protected virtual void 世丗丆丏丝丙丑丞丙() { }

	internal void 丝丐丙丆丁业丗丟世(TrainPathController 丈丕丄万上丗上世丄) { }

	private void 丝丒下丞且且一丏丅() { }

	protected virtual void 丟丛丏万丕丂丐下业() { }

	protected virtual void 丟丟丐丁丏专丌一丅(float 一一业上业丗丗世丟) { }

}
