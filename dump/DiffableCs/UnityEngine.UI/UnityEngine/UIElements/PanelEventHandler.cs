namespace UnityEngine.UIElements;

[AddComponentMenu("UI Toolkit/Panel Event Handler (UI Toolkit)")]
public class PanelEventHandler : UIBehaviour, IPointerMoveHandler, IEventSystemHandler, IPointerUpHandler, IPointerDownHandler, ISubmitHandler, ICancelHandler, IMoveHandler, IScrollHandler, ISelectHandler, IDeselectHandler, IPointerExitHandler, IPointerEnterHandler, IRuntimePanelComponent, IPointerClickHandler
{
	private class PointerEvent : IPointerEvent
	{
		[CompilerGenerated]
		private int <pointerId>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private string <pointerType>k__BackingField; //Field offset: 0x18
		[CompilerGenerated]
		private bool <isPrimary>k__BackingField; //Field offset: 0x20
		[CompilerGenerated]
		private int <button>k__BackingField; //Field offset: 0x24
		[CompilerGenerated]
		private int <pressedButtons>k__BackingField; //Field offset: 0x28
		[CompilerGenerated]
		private Vector3 <position>k__BackingField; //Field offset: 0x2C
		[CompilerGenerated]
		private Vector3 <localPosition>k__BackingField; //Field offset: 0x38
		[CompilerGenerated]
		private Vector3 <deltaPosition>k__BackingField; //Field offset: 0x44
		[CompilerGenerated]
		private float <deltaTime>k__BackingField; //Field offset: 0x50
		[CompilerGenerated]
		private int <clickCount>k__BackingField; //Field offset: 0x54
		[CompilerGenerated]
		private float <pressure>k__BackingField; //Field offset: 0x58
		[CompilerGenerated]
		private float <tangentialPressure>k__BackingField; //Field offset: 0x5C
		[CompilerGenerated]
		private float <altitudeAngle>k__BackingField; //Field offset: 0x60
		[CompilerGenerated]
		private float <azimuthAngle>k__BackingField; //Field offset: 0x64
		[CompilerGenerated]
		private float <twist>k__BackingField; //Field offset: 0x68
		[CompilerGenerated]
		private Vector2 <tilt>k__BackingField; //Field offset: 0x6C
		[CompilerGenerated]
		private PenStatus <penStatus>k__BackingField; //Field offset: 0x74
		[CompilerGenerated]
		private Vector2 <radius>k__BackingField; //Field offset: 0x78
		[CompilerGenerated]
		private Vector2 <radiusVariance>k__BackingField; //Field offset: 0x80
		[CompilerGenerated]
		private EventModifiers <modifiers>k__BackingField; //Field offset: 0x88
		[CompilerGenerated]
		private Vector3 <screenPosition>k__BackingField; //Field offset: 0x8C
		[CompilerGenerated]
		private Vector3 <screenDelta>k__BackingField; //Field offset: 0x98
		[CompilerGenerated]
		private Ray <worldRay>k__BackingField; //Field offset: 0xA4
		[CompilerGenerated]
		private UIDocument <document>k__BackingField; //Field offset: 0xC0
		[CompilerGenerated]
		private VisualElement <elementTarget>k__BackingField; //Field offset: 0xC8
		[CompilerGenerated]
		private VisualElement <elementUnderPointer>k__BackingField; //Field offset: 0xD0

		public bool actionKey
		{
			 get { } //Length: 134
		}

		public float altitudeAngle
		{
			[CompilerGenerated]
			 get { } //Length: 6
			[CompilerGenerated]
			private set { } //Length: 6
		}

		public bool altKey
		{
			 get { } //Length: 11
		}

		public float azimuthAngle
		{
			[CompilerGenerated]
			 get { } //Length: 6
			[CompilerGenerated]
			private set { } //Length: 6
		}

		public int button
		{
			[CompilerGenerated]
			 get { } //Length: 4
			[CompilerGenerated]
			private set { } //Length: 4
		}

		public int clickCount
		{
			[CompilerGenerated]
			 get { } //Length: 4
			[CompilerGenerated]
			private set { } //Length: 4
		}

		public bool commandKey
		{
			 get { } //Length: 11
		}

		public bool ctrlKey
		{
			 get { } //Length: 11
		}

		public Vector3 deltaPosition
		{
			[CompilerGenerated]
			 get { } //Length: 19
			[CompilerGenerated]
			private set { } //Length: 16
		}

		public float deltaTime
		{
			[CompilerGenerated]
			 get { } //Length: 6
			[CompilerGenerated]
			private set { } //Length: 6
		}

		public UIDocument document
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 19
		}

		public VisualElement elementTarget
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 19
		}

		public VisualElement elementUnderPointer
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 19
		}

		public bool isPrimary
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 4
		}

		public Vector3 localPosition
		{
			[CompilerGenerated]
			 get { } //Length: 19
			[CompilerGenerated]
			private set { } //Length: 16
		}

		public EventModifiers modifiers
		{
			[CompilerGenerated]
			 get { } //Length: 7
			[CompilerGenerated]
			private set { } //Length: 7
		}

		public PenStatus penStatus
		{
			[CompilerGenerated]
			 get { } //Length: 4
			[CompilerGenerated]
			private set { } //Length: 4
		}

		public int pointerId
		{
			[CompilerGenerated]
			 get { } //Length: 4
			[CompilerGenerated]
			private set { } //Length: 4
		}

		public string pointerType
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 13
		}

		public Vector3 position
		{
			[CompilerGenerated]
			 get { } //Length: 19
			[CompilerGenerated]
			private set { } //Length: 16
		}

		public int pressedButtons
		{
			[CompilerGenerated]
			 get { } //Length: 4
			[CompilerGenerated]
			private set { } //Length: 4
		}

		public float pressure
		{
			[CompilerGenerated]
			 get { } //Length: 6
			[CompilerGenerated]
			private set { } //Length: 6
		}

		public Vector2 radius
		{
			[CompilerGenerated]
			 get { } //Length: 19
			[CompilerGenerated]
			private set { } //Length: 5
		}

		public Vector2 radiusVariance
		{
			[CompilerGenerated]
			 get { } //Length: 25
			[CompilerGenerated]
			private set { } //Length: 8
		}

		public Vector3 screenDelta
		{
			[CompilerGenerated]
			 get { } //Length: 25
			[CompilerGenerated]
			private set { } //Length: 22
		}

		public Vector3 screenPosition
		{
			[CompilerGenerated]
			 get { } //Length: 25
			[CompilerGenerated]
			private set { } //Length: 22
		}

		public bool shiftKey
		{
			 get { } //Length: 10
		}

		public float tangentialPressure
		{
			[CompilerGenerated]
			 get { } //Length: 6
			[CompilerGenerated]
			private set { } //Length: 6
		}

		public Vector2 tilt
		{
			[CompilerGenerated]
			 get { } //Length: 19
			[CompilerGenerated]
			private set { } //Length: 5
		}

		public float twist
		{
			[CompilerGenerated]
			 get { } //Length: 6
			[CompilerGenerated]
			private set { } //Length: 6
		}

		public Ray worldRay
		{
			[CompilerGenerated]
			 get { } //Length: 27
			[CompilerGenerated]
			private set { } //Length: 24
		}

		public PointerEvent() { }

		[CompilerGenerated]
		internal static bool <Read>g__InRange|114_0(int i, int start, int count) { }

		public bool ComputeTarget(BaseRuntimePanel panel) { }

		public bool get_actionKey() { }

		[CompilerGenerated]
		public float get_altitudeAngle() { }

		public bool get_altKey() { }

		[CompilerGenerated]
		public float get_azimuthAngle() { }

		[CompilerGenerated]
		public int get_button() { }

		[CompilerGenerated]
		public int get_clickCount() { }

		public bool get_commandKey() { }

		public bool get_ctrlKey() { }

		[CompilerGenerated]
		public Vector3 get_deltaPosition() { }

		[CompilerGenerated]
		public float get_deltaTime() { }

		[CompilerGenerated]
		public UIDocument get_document() { }

		[CompilerGenerated]
		public VisualElement get_elementTarget() { }

		[CompilerGenerated]
		public VisualElement get_elementUnderPointer() { }

		[CompilerGenerated]
		public bool get_isPrimary() { }

		[CompilerGenerated]
		public Vector3 get_localPosition() { }

		[CompilerGenerated]
		public EventModifiers get_modifiers() { }

		[CompilerGenerated]
		public PenStatus get_penStatus() { }

		[CompilerGenerated]
		public int get_pointerId() { }

		[CompilerGenerated]
		public string get_pointerType() { }

		[CompilerGenerated]
		public Vector3 get_position() { }

		[CompilerGenerated]
		public int get_pressedButtons() { }

		[CompilerGenerated]
		public float get_pressure() { }

		[CompilerGenerated]
		public Vector2 get_radius() { }

		[CompilerGenerated]
		public Vector2 get_radiusVariance() { }

		[CompilerGenerated]
		public Vector3 get_screenDelta() { }

		[CompilerGenerated]
		public Vector3 get_screenPosition() { }

		public bool get_shiftKey() { }

		[CompilerGenerated]
		public float get_tangentialPressure() { }

		[CompilerGenerated]
		public Vector2 get_tilt() { }

		[CompilerGenerated]
		public float get_twist() { }

		[CompilerGenerated]
		public Ray get_worldRay() { }

		private Vector3 GetPanelPosition(VisualElement pickedElement, UIDocument document, Ray worldRay) { }

		public void Read(PanelEventHandler self, PointerEventData eventData, PointerEventType eventType) { }

		[CompilerGenerated]
		private void set_altitudeAngle(float value) { }

		[CompilerGenerated]
		private void set_azimuthAngle(float value) { }

		[CompilerGenerated]
		private void set_button(int value) { }

		[CompilerGenerated]
		private void set_clickCount(int value) { }

		[CompilerGenerated]
		private void set_deltaPosition(Vector3 value) { }

		[CompilerGenerated]
		private void set_deltaTime(float value) { }

		[CompilerGenerated]
		private void set_document(UIDocument value) { }

		[CompilerGenerated]
		private void set_elementTarget(VisualElement value) { }

		[CompilerGenerated]
		private void set_elementUnderPointer(VisualElement value) { }

		[CompilerGenerated]
		private void set_isPrimary(bool value) { }

		[CompilerGenerated]
		private void set_localPosition(Vector3 value) { }

		[CompilerGenerated]
		private void set_modifiers(EventModifiers value) { }

		[CompilerGenerated]
		private void set_penStatus(PenStatus value) { }

		[CompilerGenerated]
		private void set_pointerId(int value) { }

		[CompilerGenerated]
		private void set_pointerType(string value) { }

		[CompilerGenerated]
		private void set_position(Vector3 value) { }

		[CompilerGenerated]
		private void set_pressedButtons(int value) { }

		[CompilerGenerated]
		private void set_pressure(float value) { }

		[CompilerGenerated]
		private void set_radius(Vector2 value) { }

		[CompilerGenerated]
		private void set_radiusVariance(Vector2 value) { }

		[CompilerGenerated]
		private void set_screenDelta(Vector3 value) { }

		[CompilerGenerated]
		private void set_screenPosition(Vector3 value) { }

		[CompilerGenerated]
		private void set_tangentialPressure(float value) { }

		[CompilerGenerated]
		private void set_tilt(Vector2 value) { }

		[CompilerGenerated]
		private void set_twist(float value) { }

		[CompilerGenerated]
		private void set_worldRay(Ray value) { }

	}

	private enum PointerEventType
	{
		Default = 0,
		Down = 1,
		Up = 2,
	}

	private static EventModifiers s_Modifiers; //Field offset: 0x0
	private BaseRuntimePanel m_Panel; //Field offset: 0x20
	private readonly PointerEvent m_PointerEvent; //Field offset: 0x28
	private readonly List<PointerEventData> m_ContainedPointers; //Field offset: 0x30
	private float m_LastClickTime; //Field offset: 0x38
	private bool m_Selecting; //Field offset: 0x3C
	private Event m_Event; //Field offset: 0x40

	private Focusable currentFocusedElement
	{
		 get { } //Length: 63
	}

	private EventSystem eventSystem
	{
		 get { } //Length: 204
	}

	private bool isCurrentFocusedPanel
	{
		 get { } //Length: 202
	}

	public IPanel panel
	{
		 get { } //Length: 5
		 set { } //Length: 153
	}

	private GameObject selectableGameObject
	{
		 get { } //Length: 18
	}

	public PanelEventHandler() { }

	private Focusable get_currentFocusedElement() { }

	private EventSystem get_eventSystem() { }

	private bool get_isCurrentFocusedPanel() { }

	public IPanel get_panel() { }

	private GameObject get_selectableGameObject() { }

	private NavigationDeviceType GetDeviceType(BaseEventData eventData) { }

	private void LateUpdate() { }

	public void OnCancel(BaseEventData eventData) { }

	public void OnDeselect(BaseEventData eventData) { }

	protected override void OnDisable() { }

	private void OnElementBlur(BlurEvent e) { }

	private void OnElementFocus(FocusEvent e) { }

	protected override void OnEnable() { }

	public void OnMove(AxisEventData eventData) { }

	private void OnPanelDestroyed() { }

	public void OnPointerClick(PointerEventData eventData) { }

	public void OnPointerDown(PointerEventData eventData) { }

	public void OnPointerEnter(PointerEventData eventData) { }

	public void OnPointerExit(PointerEventData eventData) { }

	public void OnPointerMove(PointerEventData eventData) { }

	public void OnPointerUp(PointerEventData eventData) { }

	public void OnScroll(PointerEventData eventData) { }

	public void OnSelect(BaseEventData eventData) { }

	public void OnSubmit(BaseEventData eventData) { }

	private void ProcessImguiEvents(Focusable target) { }

	private void ProcessKeyboardEvent(Event e, Focusable target) { }

	private void ProcessTabEvent(Event e, Focusable target) { }

	private bool ReadPointerData(PointerEvent pe, PointerEventData eventData, PointerEventType eventType = 0) { }

	private void RegisterCallbacks() { }

	private void SendEvent(EventBase e, BaseEventData sourceEventData) { }

	private void SendEvent(EventBase e, Event sourceEvent) { }

	private void SendKeyDownEvent(Event e, Focusable target) { }

	private void SendKeyUpEvent(Event e, Focusable target) { }

	private void SendTabEvent(Event e, Direction direction, Focusable target) { }

	public void set_panel(IPanel value) { }

	private void UnregisterCallbacks() { }

	public void Update() { }

	private void UpdatePointerEventTarget(TPointerEvent e, PointerEvent eventData) { }

	private void UpdateWorldSpacePointers() { }

}
