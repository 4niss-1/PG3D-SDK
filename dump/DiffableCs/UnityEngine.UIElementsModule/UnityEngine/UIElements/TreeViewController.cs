namespace UnityEngine.UIElements;

public abstract class TreeViewController : BaseTreeViewController
{

	protected TreeView treeView
	{
		 get { } //Length: 114
	}

	protected TreeViewController() { }

	protected override void BindItem(VisualElement element, int index) { }

	protected override void DestroyItem(VisualElement element) { }

	protected TreeView get_treeView() { }

	protected override VisualElement MakeItem() { }

	protected override void UnbindItem(VisualElement element, int index) { }

}
