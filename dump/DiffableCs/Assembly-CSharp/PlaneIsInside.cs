//Type is in global namespace

internal sealed class PlaneIsInside : BaseIsInside
{
	[SerializeField]
	private BoxCollider _boxCollider; //Field offset: 0x50
	[SerializeField]
	private List<BoxCollider> _listCollider; //Field offset: 0x58

	public PlaneIsInside() { }

	private void Awake() { }

	public override bool IsInside(Vector3 业上丘丏丕不下上丆) { }

	public bool IsInsideBox(BoxCollider 丈丒丘丒且且东一业, Vector3 业上丘丏丕不下上丆) { }

}
