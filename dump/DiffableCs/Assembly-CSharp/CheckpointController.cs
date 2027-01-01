//Type is in global namespace

[RequireComponent(typeof(BoxCollider))]
public class CheckpointController : MonoBehaviour
{
	internal static CheckpointController 丆丐丗丘与丒丟丛万; //Field offset: 0x0
	public PlayerCheckpoint startCheckpoint; //Field offset: 0x20
	private PlayerCheckpoint 丞丕业东丅丝上丛丆; //Field offset: 0x28
	public PlayerCheckpoint savedCheckpoint; //Field offset: 0x30
	private List<PlayerCheckpoint> 不世丆且业七三丟丙; //Field offset: 0x38
	private int 丁专丕丟不不不丐丈; //Field offset: 0x40
	private float 丝丟丒丘丘丙丗丟丟; //Field offset: 0x44
	private 七丌丌丌丝东万丗丒 不丝丕丐一丌业万丆; //Field offset: 0x48
	public float reachedDistance; //Field offset: 0x50
	private int 丏丑丂丙丝东丟万丝; //Field offset: 0x54
	private bool 丑丐丁下不丞丟上丟; //Field offset: 0x58
	[HideInInspector]
	public bool runFinishedOnce; //Field offset: 0x59
	internal float 世专丈丗丐丆七丗丆; //Field offset: 0x5C
	[HideInInspector]
	public int bestLapTimeMili; //Field offset: 0x60
	[HideInInspector]
	public int lapRecordTimeMili; //Field offset: 0x64
	private bool 丑丂丑丐且且丘丌丛; //Field offset: 0x68
	private bool 丗丘东丏世三丅丘与; //Field offset: 0x69
	private bool 丛丟不丄不下丙丈丟; //Field offset: 0x6A
	private bool 丌与丐丝上东丙一丏; //Field offset: 0x6B
	private int 一丈丅东丙丙七丅丝; //Field offset: 0x6C

	public int 丆且万丆与丗丏丌丂
	{
		 get { } //Length: 4
	}

	public bool 专丛丝丏万丐丏丄丒
	{
		 get { } //Length: 195
		private set { } //Length: 4
	}

	public int 丕丆业丌丞丒丈丂丕
	{
		 get { } //Length: 220
	}

	public float 丕丙丄丟丈且万丈丛
	{
		 get { } //Length: 29
		 set { } //Length: 30
	}

	public bool 丟丒专万丙丙丙丂丄
	{
		 get { } //Length: 5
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

	public void RegisterInCheckpoint(PlayerCheckpoint 业上丘丏丕不下上丆, bool 万一万丟专东业丟丟) { }

	public void ResetCheckpoint() { }

	public void set_distancePassed(float 丁丗世下七丒丑丏丒) { }

	public void ShowLapFinishedInterface() { }

	public void StartNewLap() { }

	public void StartRun() { }

	public void TrySaveOnCheckpoint() { }

	private void Update() { }

	private void 丅丁丒丘丁丁不丄丏(float 七丁三丆世不东七丂) { }

	private void 上丞丝且丈丟一丂丟(bool 丁丗世下七丒丑丏丒) { }

	private void 丑丕专丛丑丌丙丂丑(PlayerCheckpoint 业上丘丏丕不下上丆) { }

	[CompilerGenerated]
	private void 世世丑丏一不丝丒与() { }

	private void 东丁丆丐与世丕世万(PlayerCheckpoint 业上丘丏丕不下上丆) { }

}
