namespace UnityEngine.UIElements;

[AddComponentMenu("UI Toolkit/Panel Raycaster (UI Toolkit)")]
public class PanelRaycaster : BaseRaycaster, IRuntimePanelComponent
{
	private static ScreenOverlayPanelPicker panelPicker; //Field offset: 0x0
	private BaseRuntimePanel m_Panel; //Field offset: 0x28

	public override Camera eventCamera
	{
		 get { } //Length: 3
	}

	public IPanel panel
	{
		 get { } //Length: 5
		 set { } //Length: 367
	}

	public override int renderOrderPriority
	{
		 get { } //Length: 119
	}

	private GameObject selectableGameObject
	{
		 get { } //Length: 18
	}

	public override int sortOrderPriority
	{
		 get { } //Length: 102
	}

	private static PanelRaycaster() { }

	public PanelRaycaster() { }

	public override Camera get_eventCamera() { }

	public IPanel get_panel() { }

	public override int get_renderOrderPriority() { }

	private GameObject get_selectableGameObject() { }

	public override int get_sortOrderPriority() { }

	private void OnPanelDestroyed() { }

	public override void Raycast(PointerEventData eventData, List<RaycastResult> resultAppendList) { }

	private void RegisterCallbacks() { }

	public void set_panel(IPanel value) { }

	private void UnregisterCallbacks() { }

}
