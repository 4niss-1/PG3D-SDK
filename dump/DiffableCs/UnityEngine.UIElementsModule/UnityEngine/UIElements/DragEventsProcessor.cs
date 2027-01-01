namespace UnityEngine.UIElements;

internal abstract class DragEventsProcessor
{
	internal enum DragState
	{
		None = 0,
		CanStartDrag = 1,
		Dragging = 2,
	}

	private bool m_IsRegistered; //Field offset: 0x10
	private DragState m_DragState; //Field offset: 0x14
	private Vector3 m_Start; //Field offset: 0x18
	private bool m_PendingPerformDrag; //Field offset: 0x24
	protected readonly VisualElement m_Target; //Field offset: 0x28

	protected IDragAndDrop dragAndDrop
	{
		 get { } //Length: 39
	}

	internal virtual bool isEditorContext
	{
		 get { } //Length: 199
	}

	protected virtual bool supportsDragEvents
	{
		 get { } //Length: 3
	}

	private bool useDragEvents
	{
		 get { } //Length: 81
	}

	internal DragEventsProcessor(VisualElement target) { }

	private void CancelDragAndDrop(int releaseCapturePointerId = -1) { }

	protected abstract bool CanStartDrag(Vector3 pointerPosition, EventModifiers modifiers) { }

	protected abstract void ClearDragAndDropUI(bool dragCancelled) { }

	protected IDragAndDrop get_dragAndDrop() { }

	internal virtual bool get_isEditorContext() { }

	protected virtual bool get_supportsDragEvents() { }

	private bool get_useDragEvents() { }

	private DragEventsProcessor GetDropTarget(Vector2 position) { }

	protected internal abstract void OnDrop(Vector3 pointerPosition, EventModifiers modifiers) { }

	private void OnGeometryChanged(GeometryChangedEvent evt) { }

	private void OnPointerCancelEvent(PointerCancelEvent evt) { }

	private void OnPointerCapturedOut(PointerCaptureOutEvent evt) { }

	private void OnPointerDownEvent(PointerDownEvent evt) { }

	private void OnPointerLeaveEvent(PointerLeaveEvent evt) { }

	private void OnPointerMoveEvent(PointerMoveEvent evt) { }

	private void OnPointerOutEvent(PointerOutEvent evt) { }

	internal void OnPointerUpEvent(PointerUpEvent evt) { }

	private void RegisterCallbacksFromTarget() { }

	private void RegisterCallbacksFromTarget(AttachToPanelEvent evt) { }

	protected internal abstract StartDragArgs StartDrag(Vector3 pointerPosition, EventModifiers modifiers) { }

	private void UnregisterCallbacksFromTarget(DetachFromPanelEvent evt) { }

	internal void UnregisterCallbacksFromTarget(bool unregisterPanelEvents = false) { }

	protected internal abstract void UpdateDrag(Vector3 pointerPosition, EventModifiers modifiers) { }

}
