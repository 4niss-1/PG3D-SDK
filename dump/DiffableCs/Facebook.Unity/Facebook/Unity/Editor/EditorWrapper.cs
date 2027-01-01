namespace Facebook.Unity.Editor;

internal class EditorWrapper : IEditorWrapper
{
	private IFacebookCallbackHandler callbackHandler; //Field offset: 0x10

	public EditorWrapper(IFacebookCallbackHandler callbackHandler) { }

	public void Init() { }

	public void ShowAppRequestMockDialog(Callback<ResultContainer> callback, string callbackId) { }

	private void ShowEmptyMockDialog(Callback<ResultContainer> callback, string callbackId, string title) { }

	public void ShowLoginMockDialog(Callback<ResultContainer> callback, string callbackId, string permsisions) { }

	public void ShowMockFriendFinderDialog(Callback<ResultContainer> callback, string subTitle, string callbackId) { }

	public void ShowMockShareDialog(Callback<ResultContainer> callback, string subTitle, string callbackId) { }

}
