//Type is in global namespace

[RequireComponent(typeof(UIWidget))]
public sealed class WidgetLeftEdgeClamp : MonoBehaviour
{
	[SerializeField]
	private UIWidget span; //Field offset: 0x20
	[SerializeField]
	private UIWidget limit; //Field offset: 0x28
	[Range(0, 1)]
	[SerializeField]
	private float limitRelative; //Field offset: 0x30
	[SerializeField]
	private int limitAbsolute; //Field offset: 0x34
	private UIWidget 丐丑不丛丑丗丙丄不; //Field offset: 0x38

	public WidgetLeftEdgeClamp() { }

	private void Awake() { }

	private void LateUpdate() { }

}
