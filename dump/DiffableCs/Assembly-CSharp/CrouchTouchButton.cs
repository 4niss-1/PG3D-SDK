//Type is in global namespace

public class CrouchTouchButton : TouchButton
{
	public GameObject upIcon; //Field offset: 0x88
	public GameObject downIcon; //Field offset: 0x90
	private float 三七丝一万丏丌下下; //Field offset: 0x98
	private float 一业丄丁世上丏丏不; //Field offset: 0x9C
	private bool 与丑七七丌业丌丄不; //Field offset: 0xA0
	private bool 一专世丄丟下丆丟下; //Field offset: 0xA1

	public CrouchTouchButton() { }

	public virtual void ButtonUpdate() { }

	public virtual bool CanPress() { }

	public virtual bool IsActive() { }

	public virtual void SetPressed(bool 丌业且丟丕业丏丕丏) { }

}
