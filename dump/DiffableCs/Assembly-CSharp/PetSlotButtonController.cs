//Type is in global namespace

public class PetSlotButtonController : MonoBehaviour
{
	[SerializeField]
	private ButtonHandler btnClot; //Field offset: 0x20
	[SerializeField]
	private NurserySlotController controller; //Field offset: 0x28
	[SerializeField]
	private UILabel petNameLabel; //Field offset: 0x30
	[SerializeField]
	private int slotNumber; //Field offset: 0x38

	public PetSlotButtonController() { }

	private void OnEnable() { }

	public void OnSlotClick(object 丈丌与东不丁丌丏东, EventArgs 世与丄不丕上世丄丆) { }

	public void SetPetName(string 丕丟丆丅丞上丞丅丏) { }

}
