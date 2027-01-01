namespace PGCompany.UI;

internal class BindedUI : PGBehaviour, IDisposable
{
	[SerializeField]
	public GameObject Target; //Field offset: 0x50
	[SerializeField]
	[三且丅丄专丈且丂丂]
	private Camera _guiCamera; //Field offset: 0x58
	[SerializeField]
	[三且丅丄专丈且丂丂]
	private Camera _worldCamera; //Field offset: 0x60
	[SerializeField]
	private Vector3 _addPosition; //Field offset: 0x68

	public BindedUI() { }

	public virtual void Dispose() { }

	protected virtual void LateUpdate() { }

	protected virtual void OnDestroy() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	protected virtual Vector3 丙业丅丑专世世丞丄() { }

}
