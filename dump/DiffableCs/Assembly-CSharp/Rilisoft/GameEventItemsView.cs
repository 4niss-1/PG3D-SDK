namespace Rilisoft;

internal class GameEventItemsView : MonoBehaviour
{
	private IDisposable 丆丟丄丗丌东业不上; //Field offset: 0x20
	[SerializeField]
	private UIGrid _grid; //Field offset: 0x28
	private List<GameEventItemData> 丙丑丒丝上上三三专; //Field offset: 0x30
	[SerializeField]
	private UILabel _rewardCountLabel; //Field offset: 0x38
	[SerializeField]
	private UIScrollView _scroll; //Field offset: 0x40
	[SerializeField]
	private GameEventItemGui _viewPrototype; //Field offset: 0x48
	[CompilerGenerated]
	private Action 丌丌丕丅三丘世下下; //Field offset: 0x50

	private event Action 丌丌丕丅三丘世下下
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public GameEventItemsView() { }

	private void Awake() { }

	public void Hide() { }

	protected virtual void OnDisable() { }

	private void OnEnable() { }

	public void SetItems(List<GameEventItemData> 丗丄与丛丙丏丂不丆, bool 丒世丄丞七七世丙丅 = true) { }

	public void ShowAsReward(Action 一丄三丑三丐丁丆丐) { }

	[CompilerGenerated]
	private void 下与丄丁丝三且不业(Action 丁丗世下七丒丑丏丒) { }

	private void 下丏丙三下丄上丕丒() { }

	[CompilerGenerated]
	private void 丛丗丆丏丌且丆丟不(Action 丁丗世下七丒丑丏丒) { }

}
