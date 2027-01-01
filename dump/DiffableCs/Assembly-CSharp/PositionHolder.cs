//Type is in global namespace

public class PositionHolder : MonoBehaviour
{
	public class State
	{
		public Vector3[] pos; //Field offset: 0x10
		public Vector3[] scale; //Field offset: 0x18
		public bool[] active; //Field offset: 0x20

		public State() { }

	}

	public int state; //Field offset: 0x20
	public GameObject[] obj; //Field offset: 0x28
	public State[] states; //Field offset: 0x30

	public PositionHolder() { }

	[ContextMenu("Correct Load")]
	public void CorrectLoadState() { }

	[ContextMenu("Load")]
	public void LoadState() { }

	public void SetState(int 下上丞丐专三丁三丕) { }

	private void 丅万三业丞丗丈专丐() { }

}
