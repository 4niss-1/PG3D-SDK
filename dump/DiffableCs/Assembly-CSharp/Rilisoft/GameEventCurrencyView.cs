namespace Rilisoft;

public class GameEventCurrencyView : MonoBehaviour
{
	[SerializeField]
	private UILabel _count; //Field offset: 0x20
	[SerializeField]
	private UILabel _freeCount; //Field offset: 0x28
	[SerializeField]
	private GameObject _freeObject; //Field offset: 0x30
	[SerializeField]
	private UILabel _price; //Field offset: 0x38
	[SerializeField]
	private GameObject _priceObject; //Field offset: 0x40
	[SerializeField]
	private UIBasicSprite _eventCurrencyTexture; //Field offset: 0x48
	[SerializeField]
	private bool _holdEventCurrencyTexture; //Field offset: 0x50
	[SerializeField]
	private UIBasicSprite _gemsTexture; //Field offset: 0x58
	[SerializeField]
	private UIBasicSprite _coinsTexture; //Field offset: 0x60
	[SerializeField]
	private InventoryItemView _extendedRewardView; //Field offset: 0x68
	private USPViewComponentTopUpMark 与下不丁丐丛丞丝且; //Field offset: 0x70
	[CompilerGenerated]
	private GameCurrencyData <专丒一且东丘三丙丌>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private Action<GameEventCurrencyView> 与丒丘上丄丂丄丄业; //Field offset: 0x80

	public event Action<GameEventCurrencyView> 与丒丘上丄丂丄丄业
	{
		[CompilerGenerated]
		 add { } //Length: 186
		[CompilerGenerated]
		 remove { } //Length: 186
	}

	public GameCurrencyData 上丌业丘丅丐丏丄丐
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public GameEventCurrencyView() { }

	[CompilerGenerated]
	public void add_Click(Action<GameEventCurrencyView> 丁丗世下七丒丑丏丒) { }

	private void Awake() { }

	[CompilerGenerated]
	public GameCurrencyData get_CurrencyData() { }

	private void OnClick() { }

	private void OnDestroy() { }

	[CompilerGenerated]
	public void remove_Click(Action<GameEventCurrencyView> 丁丗世下七丒丑丏丒) { }

	public void Set(GameCurrencyData 丅丄丁丝不丂丗不丞) { }

	public void SetAsFree(int 上不三且丟丈上与丛) { }

	public void SetAsFree(int 上不三且丟丈上与丛, string 丒七与东丙丙下丐七) { }

	public void SetAsFreeNoCount() { }

	public void U_Click() { }

	private void 丏下三世业与丞丌与(GameCurrencyData 丅丄丁丝不丂丗不丞) { }

	[CompilerGenerated]
	private void 丘世丞丕丕万一丞丘(GameCurrencyData 丁丗世下七丒丑丏丒) { }

	private void 东丛丗丒丛业丐东丞() { }

}
