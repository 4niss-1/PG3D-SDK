namespace UnityEngine.UI;

[AddComponentMenu("UI (Canvas)/Scroll Rect", 37)]
[DisallowMultipleComponent]
[ExecuteAlways]
[RequireComponent(typeof(RectTransform))]
[SelectionBase]
public class ScrollRect : UIBehaviour, IInitializePotentialDragHandler, IEventSystemHandler, IBeginDragHandler, IEndDragHandler, IDragHandler, IScrollHandler, ICanvasElement, ILayoutElement, ILayoutGroup, ILayoutController
{
	public enum MovementType
	{
		Unrestricted = 0,
		Elastic = 1,
		Clamped = 2,
	}

	public enum ScrollbarVisibility
	{
		Permanent = 0,
		AutoHide = 1,
		AutoHideAndExpandViewport = 2,
	}

	public class ScrollRectEvent
	{

		public ScrollRectEvent() { }

	}

	[SerializeField]
	private RectTransform m_Content; //Field offset: 0x20
	[SerializeField]
	private bool m_Horizontal; //Field offset: 0x28
	[SerializeField]
	private bool m_Vertical; //Field offset: 0x29
	[SerializeField]
	private MovementType m_MovementType; //Field offset: 0x2C
	[SerializeField]
	private float m_Elasticity; //Field offset: 0x30
	[SerializeField]
	private bool m_Inertia; //Field offset: 0x34
	[SerializeField]
	private float m_DecelerationRate; //Field offset: 0x38
	[SerializeField]
	private float m_ScrollSensitivity; //Field offset: 0x3C
	[SerializeField]
	private RectTransform m_Viewport; //Field offset: 0x40
	[SerializeField]
	private Scrollbar m_HorizontalScrollbar; //Field offset: 0x48
	[SerializeField]
	private Scrollbar m_VerticalScrollbar; //Field offset: 0x50
	[SerializeField]
	private ScrollbarVisibility m_HorizontalScrollbarVisibility; //Field offset: 0x58
	[SerializeField]
	private ScrollbarVisibility m_VerticalScrollbarVisibility; //Field offset: 0x5C
	[SerializeField]
	private float m_HorizontalScrollbarSpacing; //Field offset: 0x60
	[SerializeField]
	private float m_VerticalScrollbarSpacing; //Field offset: 0x64
	[SerializeField]
	private ScrollRectEvent m_OnValueChanged; //Field offset: 0x68
	private Vector2 m_PointerStartLocalCursor; //Field offset: 0x70
	protected Vector2 m_ContentStartPosition; //Field offset: 0x78
	private RectTransform m_ViewRect; //Field offset: 0x80
	protected Bounds m_ContentBounds; //Field offset: 0x88
	private Bounds m_ViewBounds; //Field offset: 0xA0
	private Vector2 m_Velocity; //Field offset: 0xB8
	private bool m_Dragging; //Field offset: 0xC0
	private bool m_Scrolling; //Field offset: 0xC1
	private Vector2 m_PrevPosition; //Field offset: 0xC4
	private Bounds m_PrevContentBounds; //Field offset: 0xCC
	private Bounds m_PrevViewBounds; //Field offset: 0xE4
	private bool m_HasRebuiltLayout; //Field offset: 0xFC
	private bool m_HSliderExpand; //Field offset: 0xFD
	private bool m_VSliderExpand; //Field offset: 0xFE
	private float m_HSliderHeight; //Field offset: 0x100
	private float m_VSliderWidth; //Field offset: 0x104
	private RectTransform m_Rect; //Field offset: 0x108
	private RectTransform m_HorizontalScrollbarRect; //Field offset: 0x110
	private RectTransform m_VerticalScrollbarRect; //Field offset: 0x118
	private DrivenRectTransformTracker m_Tracker; //Field offset: 0x120
	private readonly Vector3[] m_Corners; //Field offset: 0x128

	public RectTransform content
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public float decelerationRate
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	public float elasticity
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	public virtual float flexibleHeight
	{
		 get { } //Length: 9
	}

	public virtual float flexibleWidth
	{
		 get { } //Length: 9
	}

	public bool horizontal
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public float horizontalNormalizedPosition
	{
		 get { } //Length: 311
		 set { } //Length: 23
	}

	public Scrollbar horizontalScrollbar
	{
		 get { } //Length: 5
		 set { } //Length: 395
	}

	public float horizontalScrollbarSpacing
	{
		 get { } //Length: 6
		 set { } //Length: 12
	}

	public ScrollbarVisibility horizontalScrollbarVisibility
	{
		 get { } //Length: 4
		 set { } //Length: 10
	}

	private bool hScrollingNeeded
	{
		 get { } //Length: 121
	}

	public bool inertia
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public virtual int layoutPriority
	{
		 get { } //Length: 6
	}

	public virtual float minHeight
	{
		 get { } //Length: 9
	}

	public virtual float minWidth
	{
		 get { } //Length: 9
	}

	public MovementType movementType
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public Vector2 normalizedPosition
	{
		 get { } //Length: 53
		 set { } //Length: 82
	}

	public ScrollRectEvent onValueChanged
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public virtual float preferredHeight
	{
		 get { } //Length: 9
	}

	public virtual float preferredWidth
	{
		 get { } //Length: 9
	}

	private RectTransform rectTransform
	{
		 get { } //Length: 153
	}

	public float scrollSensitivity
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	public Vector2 velocity
	{
		 get { } //Length: 25
		 set { } //Length: 8
	}

	public bool vertical
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public float verticalNormalizedPosition
	{
		 get { } //Length: 319
		 set { } //Length: 26
	}

	public Scrollbar verticalScrollbar
	{
		 get { } //Length: 5
		 set { } //Length: 395
	}

	public float verticalScrollbarSpacing
	{
		 get { } //Length: 6
		 set { } //Length: 12
	}

	public ScrollbarVisibility verticalScrollbarVisibility
	{
		 get { } //Length: 4
		 set { } //Length: 10
	}

	public RectTransform viewport
	{
		 get { } //Length: 5
		 set { } //Length: 37
	}

	protected RectTransform viewRect
	{
		 get { } //Length: 293
	}

	private bool vScrollingNeeded
	{
		 get { } //Length: 121
	}

	protected ScrollRect() { }

	internal static void AdjustBounds(ref Bounds viewBounds, ref Vector2 contentPivot, ref Vector3 contentSize, ref Vector3 contentPos) { }

	public virtual void CalculateLayoutInputHorizontal() { }

	public virtual void CalculateLayoutInputVertical() { }

	private Vector2 CalculateOffset(Vector2 delta) { }

	private void EnsureLayoutHasRebuilt() { }

	public RectTransform get_content() { }

	public float get_decelerationRate() { }

	public float get_elasticity() { }

	public virtual float get_flexibleHeight() { }

	public virtual float get_flexibleWidth() { }

	public bool get_horizontal() { }

	public float get_horizontalNormalizedPosition() { }

	public Scrollbar get_horizontalScrollbar() { }

	public float get_horizontalScrollbarSpacing() { }

	public ScrollbarVisibility get_horizontalScrollbarVisibility() { }

	private bool get_hScrollingNeeded() { }

	public bool get_inertia() { }

	public virtual int get_layoutPriority() { }

	public virtual float get_minHeight() { }

	public virtual float get_minWidth() { }

	public MovementType get_movementType() { }

	public Vector2 get_normalizedPosition() { }

	public ScrollRectEvent get_onValueChanged() { }

	public virtual float get_preferredHeight() { }

	public virtual float get_preferredWidth() { }

	private RectTransform get_rectTransform() { }

	public float get_scrollSensitivity() { }

	public Vector2 get_velocity() { }

	public bool get_vertical() { }

	public float get_verticalNormalizedPosition() { }

	public Scrollbar get_verticalScrollbar() { }

	public float get_verticalScrollbarSpacing() { }

	public ScrollbarVisibility get_verticalScrollbarVisibility() { }

	public RectTransform get_viewport() { }

	protected RectTransform get_viewRect() { }

	private bool get_vScrollingNeeded() { }

	private Bounds GetBounds() { }

	public virtual void GraphicUpdateComplete() { }

	internal static Vector2 InternalCalculateOffset(ref Bounds viewBounds, ref Bounds contentBounds, bool horizontal, bool vertical, MovementType movementType, ref Vector2 delta) { }

	internal static Bounds InternalGetBounds(Vector3[] corners, ref Matrix4x4 viewWorldToLocalMatrix) { }

	public override bool IsActive() { }

	protected virtual void LateUpdate() { }

	public virtual void LayoutComplete() { }

	public virtual void OnBeginDrag(PointerEventData eventData) { }

	protected override void OnDisable() { }

	public virtual void OnDrag(PointerEventData eventData) { }

	protected override void OnEnable() { }

	public virtual void OnEndDrag(PointerEventData eventData) { }

	public virtual void OnInitializePotentialDrag(PointerEventData eventData) { }

	protected override void OnRectTransformDimensionsChange() { }

	public virtual void OnScroll(PointerEventData data) { }

	public virtual void Rebuild(CanvasUpdate executing) { }

	private static float RubberDelta(float overStretching, float viewSize) { }

	public void set_content(RectTransform value) { }

	public void set_decelerationRate(float value) { }

	public void set_elasticity(float value) { }

	public void set_horizontal(bool value) { }

	public void set_horizontalNormalizedPosition(float value) { }

	public void set_horizontalScrollbar(Scrollbar value) { }

	public void set_horizontalScrollbarSpacing(float value) { }

	public void set_horizontalScrollbarVisibility(ScrollbarVisibility value) { }

	public void set_inertia(bool value) { }

	public void set_movementType(MovementType value) { }

	public void set_normalizedPosition(Vector2 value) { }

	public void set_onValueChanged(ScrollRectEvent value) { }

	public void set_scrollSensitivity(float value) { }

	public void set_velocity(Vector2 value) { }

	public void set_vertical(bool value) { }

	public void set_verticalNormalizedPosition(float value) { }

	public void set_verticalScrollbar(Scrollbar value) { }

	public void set_verticalScrollbarSpacing(float value) { }

	public void set_verticalScrollbarVisibility(ScrollbarVisibility value) { }

	public void set_viewport(RectTransform value) { }

	protected virtual void SetContentAnchoredPosition(Vector2 position) { }

	protected void SetDirty() { }

	protected void SetDirtyCaching() { }

	private void SetHorizontalNormalizedPosition(float value) { }

	public virtual void SetLayoutHorizontal() { }

	public virtual void SetLayoutVertical() { }

	protected virtual void SetNormalizedPosition(float value, int axis) { }

	private void SetVerticalNormalizedPosition(float value) { }

	public virtual void StopMovement() { }

	private Transform UnityEngine.UI.ICanvasElement.get_transform() { }

	protected void UpdateBounds() { }

	private void UpdateCachedData() { }

	private static void UpdateOneScrollbarVisibility(bool xScrollingNeeded, bool xAxisEnabled, ScrollbarVisibility scrollbarVisibility, Scrollbar scrollbar) { }

	protected void UpdatePrevData() { }

	private void UpdateScrollbarLayout() { }

	private void UpdateScrollbars(Vector2 offset) { }

	private void UpdateScrollbarVisibility() { }

}
