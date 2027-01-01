//Type is in global namespace

public class TrainPathController : MonoBehaviour
{
	public TramPath startPath; //Field offset: 0x20
	[HideInInspector]
	public List<TramPath> allPath; //Field offset: 0x28
	[HideInInspector]
	public List<TramPath> checkpoints; //Field offset: 0x30
	private float 专业丂一下丘且万业; //Field offset: 0x38

	public TrainPathController() { }

	private void Awake() { }

	public 丂丆丆丟丕丂丘丄世 GetCheckpointsProgressFor(float 丂丏丂与世丝丙丏上) { }

	public float GetDistanceProgressFor(float 丝业丙丁丗丄丕丄丏) { }

	public TramPath GetPathByIndex(int 丒丐丑万丝丗七丕丑) { }

	public void Reset() { }

	private void 七丟东下七万七专丑(int 丒丐丑万丝丗七丕丑) { }

}
