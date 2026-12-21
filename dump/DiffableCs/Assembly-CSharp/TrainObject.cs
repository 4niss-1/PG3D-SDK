//Type is in global namespace

public class TrainObject : MonoBehaviour
{
	[HideInInspector]
	public float allPathProgress; //Field offset: 0x20
	public float wheelsSpeed; //Field offset: 0x24
	public Single[] forwardSpeed; //Field offset: 0x28
	internal float 且丘丞下专丒丏丐下; //Field offset: 0x30
	[HideInInspector]
	public float backwardSpeed; //Field offset: 0x34
	public float accelerationSpeed; //Field offset: 0x38
	public bool isMoving; //Field offset: 0x3C
	public bool movingBackward; //Field offset: 0x3D
	private int 丞业丂丙丐丁下丒且; //Field offset: 0x40
	public float startRotateDist; //Field offset: 0x44
	public PlatformController tramPlatform; //Field offset: 0x48
	public Transform ramPoint; //Field offset: 0x50
	private float 丁丌丙丑丝丑且丒丙; //Field offset: 0x58
	private float 丑丕丌丘不不丑三丐; //Field offset: 0x5C
	public float detectRaduis; //Field offset: 0x60
	public Animation _animation; //Field offset: 0x68
	public AudioClip startMoveSound; //Field offset: 0x70
	public AudioClip stopMoveSound; //Field offset: 0x78
	public AudioClip startAttackSound; //Field offset: 0x80
	public AudioClip attackSound; //Field offset: 0x88
	public GameObject moveSoundGameObject; //Field offset: 0x90
	private AudioSource 丗不丞专丝世丟丆丞; //Field offset: 0x98
	private bool 丒丗丆丏丁丙专丂世; //Field offset: 0xA0
	internal TrainPathController 专丕丆下七业东上丝; //Field offset: 0xA8
	protected float 丞丛世丈一且丞丛丑; //Field offset: 0xB0
	protected bool 丐丞且丏丗丝世万丞; //Field offset: 0xB4

	public TrainObject() { }

	private void Awake() { }

	public void CorrectProgress(float 丟丁丆丗丆丂丆与丐) { }

	public bool IsMovingBack() { }

	public bool IsMovingForward() { }

	private void LateUpdate() { }

	public void Reset() { }

	public void SetMoving(bool 万丆丑丐丐丆丌丐丛, bool 丅丕丝丅丕丄下丂丘, int 丞业丂丙丐丁下丒且) { }

	public void SetProgress(float 丟丁丆丗丆丂丆与丐) { }

	private void Start() { }

	private void Update() { }

	protected override void 一不丟丝三丕丌丄不(TramPath 丟上下不一业东万上) { }

	protected override void 丅丞且丅世七丐上丁() { }

	private void 丆丐丒丙丌不丅丄不() { }

	protected override void 三丕丏丄下丞丅一丌(TramPath 丟上下不一业东万上) { }

	private void 不丛丕丈丕世丏七专() { }

	internal void 丒丙丝上世丟丙丏丑(TrainPathController 专丕丆下七业东上丝) { }

	protected override void 专一丟万东世万丆万(float 不丞丙七世丌三三丆) { }

	private void 世三丌下丑丕一东七() { }

	protected override void 丘一世七丘东丑丂专() { }

	protected override void 丘业世万丌丙丅世专() { }

}
