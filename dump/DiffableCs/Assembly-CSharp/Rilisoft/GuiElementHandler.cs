namespace Rilisoft;

public class GuiElementHandler : MonoBehaviour
{
	[SerializeField]
	[三且丅丄专丈且丂丂]
	private GuiElementBase _element; //Field offset: 0x20
	[SerializeField]
	private PrefabHandler _prefabHandler; //Field offset: 0x28
	[SerializeField]
	private string _showOnScene; //Field offset: 0x30

	public GuiElementHandler() { }

	public virtual void HideElement() { }

	private void OnDestroy() { }

	[ContextMenu("UpdateView")]
	public virtual void ShowElement() { }

	private void Start() { }

	private void 丁丈丗东丞丞丐三丏(丕丐不一七丗世丂且 丛丟丈且丞不且丐丝) { }

	private void 丛丝丈一且丘一丌专(丕丐不一七丗世丂且 丛丟丈且丞不且丐丝) { }

}
