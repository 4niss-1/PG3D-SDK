//Type is in global namespace

public abstract class AbstractMessageItem : MonoBehaviour
{
	public bool isRead; //Field offset: 0x20
	public string timeStamp; //Field offset: 0x28
	protected UIPanel 丏且且丛丂丟万丄丁; //Field offset: 0x30
	protected Transform 丟丞世专上丆七丑丟; //Field offset: 0x38
	public int myWrapIndex; //Field offset: 0x40

	protected AbstractMessageItem() { }

	public abstract void SetBackground(上万丅丂丘丈丅丂东 丌且丁丘丈丗丅丒丅) { }

	public abstract void SetFon(bool 专丗丆丈丏三丆丝丏) { }

	public abstract void SetWidth(int 业丙丕丒丈东万丙丘) { }

}
