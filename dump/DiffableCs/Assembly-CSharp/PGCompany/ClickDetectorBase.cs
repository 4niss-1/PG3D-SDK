namespace PGCompany;

internal abstract class ClickDetectorBase : PGBehaviour
{
	[SerializeField]
	protected BoxCollider _collider; //Field offset: 0x50
	[SerializeField]
	private bool _isWorkInOffline; //Field offset: 0x58
	private Coroutine 丆丛丙丛东且丙丞丅; //Field offset: 0x60

	protected ClickDetectorBase() { }

	private void Awake() { }

	public void HandleClicked() { }

	private void OnDisable() { }

	private void OnEnable() { }

	protected abstract void 丂上东丕与丛丁不丒() { }

	protected abstract bool 丅且丂丘丞上丗丛一() { }

	private void 上东三丕丝丁与丟世() { }

	protected abstract void 丌丌丟丞丈丌下丛三() { }

	protected abstract Vector3 丑丅丂丐下丌丛丐下() { }

	protected abstract void 丘万丌下专丁丟丙丂() { }

	protected void 丘与丅丂且丐丆世丁() { }

	protected abstract bool 东丈丘丅丛上下丒与() { }

}
