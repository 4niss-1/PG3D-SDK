namespace Rilisoft;

internal class GameEventItemsView : MonoBehaviour
{
	private IDisposable 业丆丘上丛专一丛丅; //Field offset: 0x20
	[SerializeField]
	private UIGrid _grid; //Field offset: 0x28
	private List<GameEventItemData> 丒丐七下丑丁丕丘丅; //Field offset: 0x30
	[SerializeField]
	private UILabel _rewardCountLabel; //Field offset: 0x38
	[SerializeField]
	private UIScrollView _scroll; //Field offset: 0x40
	[SerializeField]
	private GameEventItemGui _viewPrototype; //Field offset: 0x48
	[CompilerGenerated]
	private Action 丁丈三丑丑三丘丄下; //Field offset: 0x50

	private event Action 丁丈三丑丑三丘丄下
	{
		[CompilerGenerated]
		private add { } //Length: 158
		[CompilerGenerated]
		private remove { } //Length: 158
	}

	public GameEventItemsView() { }

	private void Awake() { }

	public void Hide() { }

	protected override void OnDisable() { }

	private void OnEnable() { }

	public void SetItems(List<GameEventItemData> 世丟丞丝三丝丗丁丆, bool 丒丟与丏不丞专丙丝 = true) { }

	public void ShowAsReward(Action 丄丗丐丝三三丏丒丐) { }

	[CompilerGenerated]
	private void 万丛不丄上一丝丅丂(Action 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	private void 丐丕丈与丗万万丕上(Action 丒丂丐丘丂三丅丐丕) { }

	private void 丗丌丌世万丟三丞七() { }

}
