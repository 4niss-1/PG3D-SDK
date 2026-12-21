//Type is in global namespace

internal sealed class StorageExplanation : MonoBehaviour
{
	private static StorageExplanation s_firstInstance; //Field offset: 0x0
	private IDisposable _backSubscription; //Field offset: 0x20
	private Action _continueCallback; //Field offset: 0x28
	[SerializeField]
	private GameObject _window; //Field offset: 0x30

	internal static StorageExplanation Instance
	{
		internal get { } //Length: 54
	}

	public StorageExplanation() { }

	private void Awake() { }

	internal static StorageExplanation get_Instance() { }

	public void HandleContinue() { }

	public void HandleQuit() { }

	public void SetContinueCallback(Action 丟且丕丌丐丝丐丘丝) { }

	public void SetVisibiliity(bool 丂丑丛丏一一下丏丘) { }

}
