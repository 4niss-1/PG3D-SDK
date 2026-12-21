namespace Rilisoft;

internal sealed class OfferwallWatchPanel : MonoBehaviour
{
	[CompilerGenerated]
	private EventHandler ClosePressed; //Field offset: 0x20
	[CompilerGenerated]
	private EventHandler WatchPressed; //Field offset: 0x28
	[SerializeField]
	private UILabel _watchHeader; //Field offset: 0x30
	[SerializeField]
	private UILabel _watchTimer; //Field offset: 0x38
	[SerializeField]
	private UIButton _watchButton; //Field offset: 0x40
	[SerializeField]
	private UILabel _rewardGemsLabel; //Field offset: 0x48
	[SerializeField]
	private UILabel _rewardCoinsLabel; //Field offset: 0x50

	internal event EventHandler 专丄丒丂丆专丞丑丐
	{
		[CompilerGenerated]
		internal add { } //Length: 158
		[CompilerGenerated]
		internal remove { } //Length: 158
	}

	internal event EventHandler 丗丏丝丅七丙上丕一
	{
		[CompilerGenerated]
		internal add { } //Length: 158
		[CompilerGenerated]
		internal remove { } //Length: 158
	}

	internal UILabel RewardCoinsLabel
	{
		internal get { } //Length: 5
	}

	internal UILabel RewardGemsLabel
	{
		internal get { } //Length: 5
	}

	internal UIButton WatchButton
	{
		internal get { } //Length: 5
	}

	internal UILabel WatchHeader
	{
		internal get { } //Length: 5
	}

	internal UILabel WatchTimer
	{
		internal get { } //Length: 5
	}

	public OfferwallWatchPanel() { }

	internal UILabel get_RewardCoinsLabel() { }

	internal UILabel get_RewardGemsLabel() { }

	internal UIButton get_WatchButton() { }

	internal UILabel get_WatchHeader() { }

	internal UILabel get_WatchTimer() { }

	public void OnClose() { }

	public void OnWatch() { }

	[CompilerGenerated]
	internal void 三不丈丆丈丁丆丑丑(EventHandler 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	internal void 丒丁三丈万世丛丏不(EventHandler 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	internal void 且丅下东丞丂不一三(EventHandler 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	internal void 丞三丄丙丐丛丝丒且(EventHandler 丒丂丐丘丂三丅丐丕) { }

}
