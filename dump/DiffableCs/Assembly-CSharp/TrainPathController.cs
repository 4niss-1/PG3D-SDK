//Type is in global namespace

public class TrainPathController : MonoBehaviour
{
	public TramPath startPath; //Field offset: 0x20
	[HideInInspector]
	public List<TramPath> allPath; //Field offset: 0x28
	[HideInInspector]
	public List<TramPath> checkpoints; //Field offset: 0x30
	private float 一七丕丈丗业丈且世; //Field offset: 0x38

	public TrainPathController() { }

	private void Awake() { }

	public 业东丘且丕一专专丞 GetCheckpointsProgressFor(float 业丈且丞三与丟丙丞) { }

	public float GetDistanceProgressFor(float 丟丁丆丗丆丂丆与丐) { }

	public TramPath GetPathByIndex(int 丄三东丂丘丅丅丄一) { }

	public void Reset() { }

	private void 丁丑丏三一丕丗上丑(int 丄三东丂丘丅丅丄一) { }

}
