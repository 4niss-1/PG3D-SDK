namespace Rilisoft;

[ExecuteInEditMode]
[RequireComponent(typeof(Collider))]
public abstract class AreaBase : MonoBehaviour
{
	internal const string 丝丘专丝上丄上丌丆; //Field offset: 0x0
	internal const string 上丞丟上丂丞且丝不; //Field offset: 0x0
	[SerializeField]
	private string _description; //Field offset: 0x20
	[SerializeField]
	private bool _drawGizmo; //Field offset: 0x28
	[SerializeField]
	private Color _gizmoColor; //Field offset: 0x2C
	[SerializeField]
	private Color _gizmoOutlineColor; //Field offset: 0x3C
	private Collider 丝业丁丁不专丌专丕; //Field offset: 0x50
	[SerializeField]
	[三且丅丄专丈且丂丂]
	private bool _isActive; //Field offset: 0x58

	protected AreaBase() { }

	protected virtual void Awake() { }

	public virtual void CheckIn(GameObject 下丛丏且丒丕丄丒丕) { }

	public virtual void CheckOut(GameObject 丑丗丛专东丐下专丐) { }

	private void Start() { }

}
