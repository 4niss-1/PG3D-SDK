namespace UnityEngine.UIElements;

[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
internal class TwoPaneSplitViewResizer : PointerManipulator
{
	private Vector3 m_Start; //Field offset: 0x28
	protected bool m_Active; //Field offset: 0x34
	private TwoPaneSplitView m_SplitView; //Field offset: 0x38
	private int m_Direction; //Field offset: 0x40
	private float m_Delta; //Field offset: 0x44

	private VisualElement fixedPane
	{
		 get { } //Length: 30
	}

	private float fixedPaneMargins
	{
		 get { } //Length: 276
	}

	private float fixedPaneMinDimension
	{
		 get { } //Length: 160
	}

	private VisualElement flexedPane
	{
		 get { } //Length: 30
	}

	private float flexedPaneMargin
	{
		 get { } //Length: 276
	}

	private float flexedPaneMinDimension
	{
		 get { } //Length: 160
	}

	private TwoPaneSplitViewOrientation orientation
	{
		 get { } //Length: 29
	}

	public TwoPaneSplitViewResizer(TwoPaneSplitView splitView, int dir) { }

	public void ApplyDelta(float delta) { }

	private VisualElement get_fixedPane() { }

	private float get_fixedPaneMargins() { }

	private float get_fixedPaneMinDimension() { }

	private VisualElement get_flexedPane() { }

	private float get_flexedPaneMargin() { }

	private float get_flexedPaneMinDimension() { }

	private TwoPaneSplitViewOrientation get_orientation() { }

	protected void InterruptPointerMove(PointerMoveEvent e) { }

	protected void OnPointerDown(PointerDownEvent e) { }

	protected void OnPointerMove(PointerMoveEvent e) { }

	protected void OnPointerUp(PointerUpEvent e) { }

	protected override void RegisterCallbacksOnTarget() { }

	protected override void UnregisterCallbacksFromTarget() { }

}
