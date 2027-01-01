//Type is in global namespace

public class MaxSegment
{
	[SerializeField]
	private int key; //Field offset: 0x10
	[SerializeField]
	private List<int> values; //Field offset: 0x18

	public MaxSegment(int key, List<int> values) { }

	public int GetKey() { }

	public List<int> GetValues() { }

}
