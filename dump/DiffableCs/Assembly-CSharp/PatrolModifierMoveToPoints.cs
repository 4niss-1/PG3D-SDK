//Type is in global namespace

internal sealed class PatrolModifierMoveToPoints : PatrolModifierController
{
	private struct NodePoint
	{
		public Vector3 startPoint; //Field offset: 0x0
		public Vector3 endPoint; //Field offset: 0xC
		public float distance; //Field offset: 0x18
		public float lastDistance; //Field offset: 0x1C

	}

	private List<Vector3> 丘上上丕丛丅丑一万; //Field offset: 0x50
	[SerializeField]
	private List<NodePoint> _nodePoint; //Field offset: 0x58
	private float 丄丌万丆丟七万丈丅; //Field offset: 0x60
	private int 七丙东东丒丝丌丙三; //Field offset: 0x64
	private List<Vector3> 且丂一丄世丂丏下万; //Field offset: 0x68

	public PatrolModifierMoveToPoints() { }

	private void Update() { }

	internal virtual void 丂丕丏七丐丁丕下一() { }

	internal List<Vector3> 万丏丄丝丄且丏丄丝() { }

	internal virtual bool 丈丄专丟丗业且不丘() { }

	internal virtual Vector3 丌丅世丗丆七丏东业() { }

	internal void 丕专丗不且丐丒不业(List<Vector3> 三下丄专丄万七下下) { }

	internal virtual bool 丘上东世丗丘丞丁且(Vector3 丟丛丕业丆丈三丏丘) { }

}
