namespace PGCompany;

internal abstract class ClickDetectorBase : PGBehaviour
{
	[SerializeField]
	protected BoxCollider _collider; //Field offset: 0x50
	[SerializeField]
	private bool _isWorkInOffline; //Field offset: 0x58
	private Coroutine 丌丅丝七与世丛丕丌; //Field offset: 0x60

	protected ClickDetectorBase() { }

	private void Awake() { }

	public void HandleClicked() { }

	private void OnDisable() { }

	private void OnEnable() { }

	protected abstract void 一丟丄丂丅丘丈世丌() { }

	protected abstract bool 丅丕丆不丄丗一下业() { }

	protected void 专不丘丌丝丟丛下专() { }

	protected abstract bool 丕丑专三丐丙丆丑万() { }

	protected abstract void 丘上上丕三丒专丛丁() { }

	protected abstract Vector3 丙丈七三丝丈七世上() { }

	protected abstract void 丙丌与三丐不且丈丅() { }

	private void 东丐上丛丕东业丑丕() { }

}
