namespace Rilisoft;

[ExecuteInEditMode]
[RequireComponent(typeof(Collider))]
public abstract class AreaBase : MonoBehaviour
{
	internal const string 丂丟丟下丝丟丈丕且; //Field offset: 0x0
	internal const string 专上丒丑东上且一丟; //Field offset: 0x0
	[SerializeField]
	private string _description; //Field offset: 0x20
	[SerializeField]
	private bool _drawGizmo; //Field offset: 0x28
	[SerializeField]
	private Color _gizmoColor; //Field offset: 0x2C
	[SerializeField]
	private Color _gizmoOutlineColor; //Field offset: 0x3C
	private Collider 丝且丟丑与丏丁丐丝; //Field offset: 0x50
	[SerializeField]
	[丟世世三下一七丆丄]
	private bool _isActive; //Field offset: 0x58

	protected AreaBase() { }

	protected override void Awake() { }

	public override void CheckIn(GameObject 丟丛上丗三丒丗丘丁) { }

	public override void CheckOut(GameObject 丘丞丏下且丛丒上丈) { }

	private void Start() { }

}
