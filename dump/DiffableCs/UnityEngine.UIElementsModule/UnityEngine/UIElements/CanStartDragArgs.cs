namespace UnityEngine.UIElements;

[IsReadOnly]
public struct CanStartDragArgs
{
	public readonly VisualElement draggedElement; //Field offset: 0x0
	public readonly int id; //Field offset: 0x8
	public readonly IEnumerable<int> selectedIds; //Field offset: 0x10
	internal readonly EventModifiers modifiers; //Field offset: 0x18

	internal CanStartDragArgs(VisualElement draggedElement, int id, IEnumerable<int> selectedIds, EventModifiers modifiers) { }

}
