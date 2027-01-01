namespace CubicId.Sdk.UI;

public class Popup : MonoBehaviour
{
	protected UIManager uiManager; //Field offset: 0x20

	public Popup() { }

	public virtual void ButtonOkClick() { }

	public void Initialize(UIManager manager) { }

}
