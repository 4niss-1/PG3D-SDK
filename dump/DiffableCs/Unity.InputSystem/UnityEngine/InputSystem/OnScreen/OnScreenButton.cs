namespace UnityEngine.InputSystem.OnScreen;

[AddComponentMenu("Input/On-Screen Button")]
[HelpURL("https://docs.unity3d.com/Packages/com.unity.inputsystem@1.19/manual/OnScreen.html#on-screen-buttons")]
public class OnScreenButton : OnScreenControl, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler
{
	[InputControl(layout = "Button")]
	[SerializeField]
	private string m_ControlPath; //Field offset: 0x38

	protected override string controlPathInternal
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public OnScreenButton() { }

	protected override string get_controlPathInternal() { }

	public void OnPointerDown(PointerEventData eventData) { }

	public void OnPointerUp(PointerEventData eventData) { }

	protected override void set_controlPathInternal(string value) { }

}
