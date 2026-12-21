//Type is in global namespace

internal sealed class BoxIsInside : BaseIsInside
{
	[SerializeField]
	private BoxCollider _boxCollider; //Field offset: 0x50
	[SerializeField]
	private List<BoxCollider> _listCollider; //Field offset: 0x58

	public BoxIsInside() { }

	private void Awake() { }

	public virtual bool IsInside(Vector3 丟上下不一业东万上) { }

	public bool IsInsideBox(BoxCollider 业丈丈一丌丌丘三丑, Vector3 丟上下不一业东万上) { }

	public void SetRadius(float 与丗丄七丛一丅丝丝) { }

}
