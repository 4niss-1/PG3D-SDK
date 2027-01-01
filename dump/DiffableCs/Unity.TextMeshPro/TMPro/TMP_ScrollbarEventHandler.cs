namespace TMPro;

public class TMP_ScrollbarEventHandler : MonoBehaviour, IPointerClickHandler, IEventSystemHandler, ISelectHandler, IDeselectHandler
{
	public bool isSelected; //Field offset: 0x20

	public TMP_ScrollbarEventHandler() { }

	public void OnDeselect(BaseEventData eventData) { }

	public void OnPointerClick(PointerEventData eventData) { }

	public void OnSelect(BaseEventData eventData) { }

}
