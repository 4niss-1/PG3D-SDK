//Type is in global namespace

public class ButtonBannerBase : MonoBehaviour
{
	[HideInInspector]
	public int indexBut; //Field offset: 0x20
	public int priorityShow; //Field offset: 0x24

	public ButtonBannerBase() { }

	public virtual bool BannerIsActive() { }

	public virtual void OnChangeLocalize() { }

	private void OnClick() { }

	public virtual void OnClickButton() { }

	public virtual void OnHide() { }

	private void OnPress(bool 丁业丐丏丈业丕一专) { }

	public virtual void OnShow() { }

	public virtual void OnUpdateParameter() { }

}
