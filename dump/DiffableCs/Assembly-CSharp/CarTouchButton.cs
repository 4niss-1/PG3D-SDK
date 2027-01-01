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

	public override void ButtonUpdate() { }

	public override bool CanPress() { }

	public override bool IsActive() { }

	protected override void OnEnable() { }

	public override void SetPressed(bool 丏丅丂世下丅丑东丝) { }

	private bool 丙丗业丆丟丕世丛丅() { }

}
