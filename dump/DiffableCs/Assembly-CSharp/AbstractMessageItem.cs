//Type is in global namespace

public abstract class AbstractMessageItem : MonoBehaviour
{
	public bool isRead; //Field offset: 0x20
	public string timeStamp; //Field offset: 0x28
	protected UIPanel 丕专下丕丕一丑丈业; //Field offset: 0x30
	protected Transform 与且七丒上下丂丁七; //Field offset: 0x38
	public int myWrapIndex; //Field offset: 0x40

	protected AbstractMessageItem() { }

	public abstract void SetBackground(丞丘丈丅与下丗丘世 丂丈丙丞丌专丏一丌) { }

	public abstract void SetFon(bool 丟丟丘丘专三丘一丁) { }

	public abstract void SetWidth(int 丟专七且丂丛丞专丌) { }

}
