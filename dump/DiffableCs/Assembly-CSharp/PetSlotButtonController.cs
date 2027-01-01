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

	public void OnSlotClick(object 丄世下七丄丏丟下丗, EventArgs 上丙丈下丆丞丕世丒) { }

	public void SetPetName(string 丘丗下丝丆丂七下专) { }

}
