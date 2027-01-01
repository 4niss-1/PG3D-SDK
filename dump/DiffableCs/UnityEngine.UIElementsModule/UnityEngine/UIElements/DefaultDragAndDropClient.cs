namespace UnityEngine.UIElements;

internal class DefaultDragAndDropClient : DragAndDropData, IDragAndDrop
{
	private readonly Hashtable m_GenericData; //Field offset: 0x18
	private Label m_DraggedInfoLabel; //Field offset: 0x20
	private DragVisualMode m_VisualMode; //Field offset: 0x28
	private IReadOnlyList<EntityId> m_EntityIds; //Field offset: 0x30

	public DragAndDropData data
	{
		 get { } //Length: 4
	}

	public override object source
	{
		 get { } //Length: 72
	}

	public DefaultDragAndDropClient() { }

	public void AcceptDrag() { }

	public void DragCleanup() { }

	public DragAndDropData get_data() { }

	public override object get_source() { }

	public override object GetGenericData(string key) { }

	public void SetVisualMode(DragVisualMode mode) { }

	public void StartDrag(StartDragArgs args, Vector3 pointerPosition) { }

	public void UpdateDrag(Vector3 pointerPosition) { }

}
