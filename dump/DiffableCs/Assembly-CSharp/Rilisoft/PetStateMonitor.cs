namespace Rilisoft;

public abstract class PetStateMonitor : MonoBehaviour
{
	private PetEngine 一与不丅且东世丟一; //Field offset: 0x20
	[SerializeField]
	protected 东丞且丗与丗丆丏不 LookToState; //Field offset: 0x28

	internal PetEngine 丐丆一不丒丅丆丅丗
	{
		 get { } //Length: 187
	}

	protected PetStateMonitor() { }

	protected virtual void Awake() { }

	protected abstract void 丏与丙丐一丛丌丗丈() { }

	protected abstract void 世万丏东丕丄丙丟专() { }

	private void 丘丞丟丂丒丑世东丘(东丞且丗与丗丆丏不 丂丑世丂世丟丐丁丂, 东丞且丗与丗丆丏不 丛丐丛丁三丂丙丌丄) { }

	internal PetEngine 丝丆与丐丘丗丏丄七() { }

	protected virtual void 丟丐七不丗七丁丐丈() { }

}
