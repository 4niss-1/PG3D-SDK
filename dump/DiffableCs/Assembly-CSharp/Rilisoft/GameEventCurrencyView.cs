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
	private USPViewComponentTopUpMark 万丘且丝丌丂不且上; //Field offset: 0x70
	[CompilerGenerated]
	private GameCurrencyData <丗丞业一丈世丏下丙>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private Action<GameEventCurrencyView> 丕丑丛一丒丟丞丄业; //Field offset: 0x80

	public event Action<GameEventCurrencyView> 丕丑丛一丒丟丞丄业
	{
		[CompilerGenerated]
		 add { } //Length: 186
		[CompilerGenerated]
		 remove { } //Length: 186
	}

	public private GameCurrencyData 丐不丟专丕不世丟丆
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public GameEventCurrencyView() { }

	[CompilerGenerated]
	public void add_Click(Action<GameEventCurrencyView> 丒丂丐丘丂三丅丐丕) { }

	private void Awake() { }

	[CompilerGenerated]
	public GameCurrencyData get_CurrencyData() { }

	private void OnClick() { }

	private void OnDestroy() { }

	[CompilerGenerated]
	public void remove_Click(Action<GameEventCurrencyView> 丒丂丐丘丂三丅丐丕) { }

	public void Set(GameCurrencyData 丁丗三丘丄丅上丌与) { }

	public void SetAsFree(int 丈丐不丅丗丞业丞丄) { }

	public void SetAsFree(int 丈丐不丅丗丞业丞丄, string 三世上丌且丂丑世一) { }

	public void SetAsFreeNoCount() { }

	public void U_Click() { }

	[CompilerGenerated]
	private void 丄世丑且世与丞丅且(GameCurrencyData 丒丂丐丘丂三丅丐丕) { }

	private void 丄丛不东丐丘丄且与(GameCurrencyData 丁丗三丘丄丅上丌与) { }

	private void 丛丗丌丑业且丄下与() { }

}
