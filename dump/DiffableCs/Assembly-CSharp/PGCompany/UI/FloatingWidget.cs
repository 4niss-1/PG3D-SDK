namespace PGCompany.UI;

[RequireComponent(typeof(UIWidget))]
internal class FloatingWidget : MonoBehaviour
{
	public enum 丒七专东与丘七丐三
	{
		None = 0,
		Lerp = 1,
		MoveTowards = 2,
	}

	[SerializeField]
	internal UIPanel ClampPanel; //Field offset: 0x20
	[SerializeField]
	internal Transform Anchor; //Field offset: 0x28
	[SerializeField]
	internal bool ClampHorizontal; //Field offset: 0x30
	[SerializeField]
	internal bool ClampVertical; //Field offset: 0x31
	[SerializeField]
	private UIWidget _sizeWidget; //Field offset: 0x38
	[SerializeField]
	private UIWidget _body; //Field offset: 0x40
	[SerializeField]
	private 丒七专东与丘七丐三 lerpType; //Field offset: 0x48
	[SerializeField]
	private float lerpParam; //Field offset: 0x4C

	public FloatingWidget() { }

	private void LateUpdate() { }

	private void OnEnable() { }

	internal void 丅丞与业世七丂万丂(Transform 丂下与上一七丄且丅, UIPanel 万不专与与丂专七且) { }

}
