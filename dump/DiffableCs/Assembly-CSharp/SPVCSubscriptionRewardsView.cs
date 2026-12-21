//Type is in global namespace

internal sealed class SPVCSubscriptionRewardsView : SPViewComponentBase
{
	private enum 业丕东丙业业一不丄 : int
	{
		None = 0,
		OnBuy = 1,
		Daily = 2,
		ResubscribeBonus = 3,
		AllDaily = 4,
	}

	[SerializeField]
	private 业丕东丙业业一不丄 _rewardsToShow; //Field offset: 0x58
	[SerializeField]
	private ItemListUI itemListUI; //Field offset: 0x60
	[SerializeField]
	private ScrollViewHelper scrollViewHelper; //Field offset: 0x68
	[SerializeField]
	private List<UIRect> rectsToUpdate; //Field offset: 0x70
	[SerializeField]
	private List<GameObject> rewardsContainer; //Field offset: 0x78
	private 丕且与三丘丄且丌专 丙丄东专下丑丅丗不; //Field offset: 0x80
	private UIScrollView 丝万业丌七与一下丘; //Field offset: 0x88
	private List<UIDragScrollView> 上丂丂三丄丑丐一且; //Field offset: 0x90

	public SPVCSubscriptionRewardsView() { }

	public virtual void Setup(丗丕一万三丘丏丄丕 丐不丝东丟七且不业) { }

	private List<七丗丛丁丗与三不万> 一丒丅业不丂丗丌丈(业丕东丙业业一不丄 一丆丄丟丙丗一丘丟) { }

	private void 丄丂丒丄丆丑丄与世() { }

	private void 丌上丑世丐丐世专七() { }

}
