//Type is in global namespace

public class CarTouchButton : TouchButton
{
	public GameObject getInVechicle; //Field offset: 0x88
	public GameObject getInPassenger; //Field offset: 0x90
	public GameObject getOutVehicle; //Field offset: 0x98
	public GameObject animObject; //Field offset: 0xA0
	public GameObject transportOwnerName; //Field offset: 0xA8
	[SerializeField]
	private GameObject controlHint; //Field offset: 0xB0
	public bool activatedForHint; //Field offset: 0xB8

	public CarTouchButton() { }

	public virtual void ButtonUpdate() { }

	public virtual bool CanPress() { }

	public virtual bool IsActive() { }

	protected virtual void OnEnable() { }

	public virtual void SetPressed(bool 丌业且丟丕业丏丕丏) { }

	private bool 丏丁不专七丒丙丆丌() { }

}
