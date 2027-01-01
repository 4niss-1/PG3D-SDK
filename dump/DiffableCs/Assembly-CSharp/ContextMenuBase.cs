//Type is in global namespace

public class ContextMenuBase : MonoBehaviour, 且东丆东丄不七一丑
{
	private IDisposable 丆丟丄丗丌东业不上; //Field offset: 0x20
	public List<ContextMenuItemBase> MenuItems; //Field offset: 0x28
	public Transform Pointer; //Field offset: 0x30

	public ContextMenuBase() { }

	public virtual void Close() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	public virtual void OnInteractWithItem(上世一丌不一丘丕丑 丈丙三丕丁万丅丅丑) { }

	public virtual void Show(Transform 世丐不世不东万丘丈, Vector3 丂七丒丌丏不万不丛) { }

	protected virtual void 丏东丛丗丅丗丑丅专(上世一丌不一丘丕丑 丈丙三丕丁万丅丅丑) { }

}
