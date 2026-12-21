namespace PGCompany.Store.MainStore.UI.Components;

internal sealed class SPVCSubscriptionLocalizator : SPViewComponentBase
{
	public enum 丁丛下丑下丕丏丟一 : int
	{
		None = 0,
		InfoTitleKey = 1,
		InfoSubtitleKey = 2,
		StoreTitleKey = 3,
		StoreSubtitleKey = 4,
		DailyTitleKey = 5,
		DailySubtitleKey = 6,
		RewardTitleKey = 7,
		DailyRewardTitleKey = 8,
		NotificationsTitleKey = 9,
	}

	[SerializeField]
	private 丁丛下丑下丕丏丟一 _localizationKey; //Field offset: 0x58
	[SerializeField]
	private UILabel[] _titleLabels; //Field offset: 0x60

	public SPVCSubscriptionLocalizator() { }

	public virtual void Setup(丗丕一万三丘丏丄丕 丐不丝东丟七且不业) { }

	private string 不上丕丈丟上七丟丆() { }

	private string 丝丞专丏且丆专丂丑(丁丛下丑下丕丏丟一 一且丂业丕万且丆与, 丕且与三丘丄且丌专 丙丄东专下丑丅丗不, 丏业丁上丗世业丆三 东丝与丅丈丄不丗丙) { }

}
