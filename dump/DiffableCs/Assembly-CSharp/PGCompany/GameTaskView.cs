namespace PGCompany;

internal class GameTaskView : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<InventoryItemView> <>9__14_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void 丄世且东丈不不丟丏(InventoryItemView x) { }

	}

	[SerializeField]
	private UILabel _descriptionLabel; //Field offset: 0x20
	[SerializeField]
	private UIButton _rewardButton; //Field offset: 0x28
	[SerializeField]
	private GameObject _mark; //Field offset: 0x30
	[SerializeField]
	private UIGrid _gridRewards; //Field offset: 0x38
	[SerializeField]
	private InventoryItemView _rewardViewExapmle; //Field offset: 0x40
	[SerializeField]
	private ProgressBarView _progressBarView; //Field offset: 0x48
	[SerializeField]
	private int _devPercentForIncrementProgress; //Field offset: 0x50
	[SerializeField]
	internal OfferItemType rewardTypeToShow; //Field offset: 0x54
	[SerializeField]
	internal List<OfferItemType> rewardTypeToIgnore; //Field offset: 0x58
	[SerializeField]
	internal bool removeBBCode; //Field offset: 0x60
	private 丝丟与丝丝且丂世丕 丞丅上丈丘丅丗丑万; //Field offset: 0x68
	private List<InventoryItemView> 丗万业上丘不业业东; //Field offset: 0x70
	private Nullable<Color> 丑不丙业丞丌专丁丌; //Field offset: 0x78

	public GameTaskView() { }

	public void U_DevComplete() { }

	public void U_DevIncrement() { }

	public void U_GiveReward() { }

	internal void 丁七丂丑丒丁丘丆丘(丝丟与丝丝且丂世丕 世丝丐丌丄三不丌丁, Nullable<Color> 丑不丙业丞丌专丁丌 = null) { }

	internal void 丆一专丝丒丗丄世一() { }

	private void 丘丐丙与丆丁世丞丟() { }

	[CompilerGenerated]
	private bool 丝丏丐丝丁丕与不丂(丅万丟丂丆丙且一丂 丈丘专丁丒万丄丒丝) { }

}
