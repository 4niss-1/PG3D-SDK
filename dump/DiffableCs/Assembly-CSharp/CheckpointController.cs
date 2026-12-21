//Type is in global namespace

[RequireComponent(typeof(BoxCollider))]
public class CheckpointController : MonoBehaviour
{
	internal static CheckpointController 三丄丌丛丏丅与丗丏; //Field offset: 0x0
	public PlayerCheckpoint startCheckpoint; //Field offset: 0x20
	private PlayerCheckpoint 丏丝丙业丏与业丝东; //Field offset: 0x28
	public PlayerCheckpoint savedCheckpoint; //Field offset: 0x30
	private List<PlayerCheckpoint> 东世丌丁丟丆丞丒丁; //Field offset: 0x38
	private int 丐专万七丙上万东丛; //Field offset: 0x40
	private float 下万丌丆丘丏丛丐丟; //Field offset: 0x44
	private 丟丞专丕丕与三三业 东丑上丌丕丙万不丘; //Field offset: 0x48
	public float reachedDistance; //Field offset: 0x50
	private int 七三丕七丄且丄丌与; //Field offset: 0x54
	private bool 专世三东丟丘丈不世; //Field offset: 0x58
	[HideInInspector]
	public bool runFinishedOnce; //Field offset: 0x59
	internal float 专万丏丄丆三专七三; //Field offset: 0x5C
	[HideInInspector]
	public int bestLapTimeMili; //Field offset: 0x60
	[HideInInspector]
	public int lapRecordTimeMili; //Field offset: 0x64
	private bool 丁不专丑丒东丒丆丁; //Field offset: 0x68
	private bool 与东丐世丒世万不丁; //Field offset: 0x69
	private bool 与丄世丑不丒丆丘丗; //Field offset: 0x6A
	private bool 且不下一万且上三丒; //Field offset: 0x6B
	private int 一丞丞丝下丒丕专丄; //Field offset: 0x6C

	public private bool 丏且上丘丑丁丏丛丌
	{
		 get { } //Length: 195
		private set { } //Length: 4
	}

	public int 丐一三一东丆业不一
	{
		 get { } //Length: 220
	}

	public float 丐一丐丏万丞丞丄丄
	{
		 get { } //Length: 29
		 set { } //Length: 30
	}

	public bool 丗丘东丒不丒丈丘且
	{
		 get { } //Length: 5
	}

	public int 东不丂丌丗丏丅七丂
	{
		 get { } //Length: 4
	}

	public CheckpointController() { }

	private void Awake() { }

	public void EndRun() { }

	public void FinishRun() { }

	public bool get_CanSaveCheckpoint() { }

	public float get_distancePassed() { }

	public bool get_finishedLap() { }

	public int get_lapTimeMili() { }

	public int get_saveCheckpointPrice() { }

	public int GetFreeCheckpointsCount() { }

	public void RegisterInCheckpoint(PlayerCheckpoint 丟上下不一业东万上, bool 丗丝丛东丁丙一世丞) { }

	public void ResetCheckpoint() { }

	public void set_distancePassed(float 丒丂丐丘丂三丅丐丕) { }

	public void ShowLapFinishedInterface() { }

	public void StartNewLap() { }

	public void StartRun() { }

	public void TrySaveOnCheckpoint() { }

	private void Update() { }

	private void 丁丛丗上丌丙七三丂(PlayerCheckpoint 丟上下不一业东万上) { }

	private void 丂万三丏与一丐东东(PlayerCheckpoint 丟上下不一业东万上) { }

	[CompilerGenerated]
	private void 丑专一丗丟专丏不业() { }

	private void 东丂不丘丑业三业丈(float 一丘丄一丆三丛丝丏) { }

	private void 东专丅丄丘万丄丈且(bool 丒丂丐丘丂三丅丐丕) { }

}
