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

	private List<Vector3> 丈丏下一业丂丝专不; //Field offset: 0x50
	[SerializeField]
	private List<NodePoint> _nodePoint; //Field offset: 0x58
	private float 万且上丙丄丐丗丐丅; //Field offset: 0x60
	private int 丛不丈三七且三丞丂; //Field offset: 0x64
	private List<Vector3> 丛丐丄万丞与丑七上; //Field offset: 0x68

	public PatrolModifierMoveToPoints() { }

	private void Update() { }

	internal override bool 丄一丁七东丘丄丐万(Vector3 丐丒与七丗东丘丟丅) { }

	internal List<Vector3> 不丞丑不专丄丂一丄() { }

	internal override bool 丑与东丘东与丘丝丒() { }

	internal override void 世且丙丝与丛丝不丗() { }

	internal override Vector3 丘且丄东丅业丁丗上() { }

	internal void 丝丌业丁世三丁丆东(List<Vector3> 与上丄丌万丞三东丘) { }

}
