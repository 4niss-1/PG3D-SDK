//Type is in global namespace

public class PositionHolder : MonoBehaviour
{
	internal class State
	{
		public Vector3[] pos; //Field offset: 0x10
		public Vector3[] scale; //Field offset: 0x18
		public Boolean[] active; //Field offset: 0x20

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

	public void SetState(int 且专丆丑与丂丟不与) { }

	private void 丟且丝丅上丕上业业() { }

}
