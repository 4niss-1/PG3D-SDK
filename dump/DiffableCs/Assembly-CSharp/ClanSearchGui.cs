//Type is in global namespace

internal sealed class ClanSearchGui : ClanMainSearchGui
{
	internal enum 丒三丘不丑专丗丞业 : int
	{
		Search = 0,
		Invites = 1,
		TopClans = 2,
	}

	public class 丞上东丌丗丂三丑丐
	{
		internal 丟丅下世丗丏丛丅与 丄丂上丛丈万丁专不; //Field offset: 0x10
		internal bool 七丐丗丆丁不丆且丁; //Field offset: 0x18

		internal 丞上东丌丗丂三丑丐(丟丅下世丗丏丛丅与 上业七与下丒与丆丘) { }

	}

	private const string 下丂丒丄世丂七丆东; //Field offset: 0x0
	private static ClanSearchGui 三丄丌丛丏丅与丗丏; //Field offset: 0x0
	private static bool 丒丟丅三丗丙丐丗丞; //Field offset: 0x8
	private IDisposable 一丑下丒丆丅丘丄丈; //Field offset: 0x50
	private bool 一丆丑三上丂丌丒丝; //Field offset: 0x58
	private bool 丁下丈丞上且不丅丒; //Field offset: 0x59
	[SerializeField]
	private UIButton backButton; //Field offset: 0x60
	private 丒三丘不丑专丗丞业 三丛丝丒丗万业与丐; //Field offset: 0x68
	[SerializeField]
	private GameObject HeaderForClaMemberContainer; //Field offset: 0x70
	private List<丟丅下世丗丏丛丅与> 丄丁丈专丁东专三丘; //Field offset: 0x78
	private List<String> 七三丘且丅丌东万业; //Field offset: 0x80
	[SerializeField]
	private UILabel invitesInfoMessageLabel; //Field offset: 0x88
	[SerializeField]
	private LoadingButton invitesRefreshButton; //Field offset: 0x90
	[Header("Invites")]
	[SerializeField]
	private GameObject invitesTabContainer; //Field offset: 0x98
	[SerializeField]
	private UIToggle invitesToggleButton; //Field offset: 0xA0
	[SerializeField]
	private DynamicWrapGrid invitesWrapGrid; //Field offset: 0xA8
	private bool 七丈世万丟丏世三丝; //Field offset: 0xB0
	[Header("JoinRequest")]
	[SerializeField]
	private GameObject joinRequestDialogObj; //Field offset: 0xB8
	[SerializeField]
	private UIInput joinRequestMessageInput; //Field offset: 0xC0
	[SerializeField]
	private LoadingButton joinRequestSendButton; //Field offset: 0xC8
	private List<丞上东丌丗丂三丑丐> 丐上丒万丑丘丕丟丝; //Field offset: 0xD0
	private Action 东丏业丑下不丈丌七; //Field offset: 0xD8
	[SerializeField]
	private GameObject searchContainerFirst; //Field offset: 0xE0
	[SerializeField]
	private UILabel searchInfoMessageLabel; //Field offset: 0xE8
	[SerializeField]
	private UIInput searchInput; //Field offset: 0xF0
	[SerializeField]
	private UIInput searchInput_First; //Field offset: 0xF8
	private string 一一丘七丈丒世丟丄; //Field offset: 0x100
	private List<丞上东丌丗丂三丑丐> 丏丕东丁丌丁丄丅丅; //Field offset: 0x108
	[SerializeField]
	private GameObject searchResultsContainer; //Field offset: 0x110
	[Header("Search")]
	[SerializeField]
	private GameObject searchTabContainer; //Field offset: 0x118
	[SerializeField]
	private UIToggle searchToggleButton; //Field offset: 0x120
	[SerializeField]
	private DynamicWrapGrid searchWrapGrid; //Field offset: 0x128
	private ClanSearchWrapGridItem 丝上丙丗丆丅丄丐丟; //Field offset: 0x130
	[Header("Common")]
	[SerializeField]
	private GameObject TabButtonsForPlayerContainer; //Field offset: 0x138
	private List<丟丅下世丗丏丛丅与> 丐丕丄丌丁丌丈上上; //Field offset: 0x140
	[SerializeField]
	private UILabel topClansInfoMessageLabel; //Field offset: 0x148
	[Header("TopClans")]
	[SerializeField]
	private GameObject topClansTabContainer; //Field offset: 0x150
	[SerializeField]
	private UIToggle topClansToggleButton; //Field offset: 0x158
	[SerializeField]
	private DynamicWrapGrid topClansWrapGrid; //Field offset: 0x160
	private bool 丞丏专丛丘丏上东且; //Field offset: 0x168

	private bool 丙七丄世丗丏丏与丗
	{
		private get { } //Length: 8
		private set { } //Length: 39
	}

	private bool 东丌丄丁不丆丘丟丄
	{
		private get { } //Length: 5
		private set { } //Length: 505
	}

	private static ClanSearchGui() { }

	public ClanSearchGui() { }

	private void Awake() { }

	public virtual void JoinClanFromSearch(string 万专万丄丐业世丐东) { }

	private void LateUpdate() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void OnSearchInputSubmit() { }

	public virtual void ShowJoinRequestDialogFromSearch(ClanSearchWrapGridItem 丗丁丌丕世与一专丏) { }

	public void U_BackRequest() { }

	public void U_CloseJoinRequstDialogClick() { }

	public void U_InvitesToggleButtonClick() { }

	public void U_RefreshInvitesButtonClick() { }

	public void U_SearchButtonClick() { }

	public void U_SearchToggleButtonClick() { }

	public void U_SendJoinRequestButtonClick() { }

	public void U_TopClansToggleButtonClick() { }

	private void 丁丒丙七下丞专丘世() { }

	private void 丁丛丌上世万下丄七() { }

	private void 丂七丗下上东丈丒丌(int 世七丟丄丟丈丕丏丝, int 丄且丙丐上丞丅且丅) { }

	private void 丂丄丟东丑丟不丂丞(string 丅丆丏丄七丂丑世七) { }

	private void 丄丅丛三丕丄丆丏丁() { }

	private void 丆七丝丝上丄丞万丅(int 丘一万一上丒七丌与, string 业丑丞世丝丟丞丂丕) { }

	private void 丆丟且七不丄专三专() { }

	private void 万专丛且丘丝且与丗(string 丅丆丏丄七丂丑世七) { }

	private void 万丞一丕丆七丌丒不() { }

	private void 上七专丗东一三丟东(List<丟丅下世丗丏丛丅与> 一丂且丏丞三丄且与) { }

	private void 上丏且东丂七三丂且(string 丅丆丏丄七丂丑世七) { }

	private void 下上丆东一丆且世丐() { }

	private void 丌丌东丄上丞丑丒不() { }

	private void 丏丙丄上东丝世上丘(丒三丘不丑专丗丞业 丅丁丐丘丕上丌丞丌) { }

	private void 丑不丌丝上一丂下丌(bool 丒丂丐丘丂三丅丐丕) { }

	private bool 丑丑东与上丏下下专() { }

	private void 专丈丝东丅世业不丞(丒三丘不丑专丗丞业 丅丁丐丘丕上丌丞丌) { }

	private void 专丐丆丅丄丌世丈上(UILabel 七万丆东丒丂丐丈丂, string 丁业丞万丌丄丘丕上) { }

	private void 专世且下丒丏丏专七(一上丗上丒不丒丈与 丁万东丅丟东丗丅丌) { }

	private void 世万丁不不丅丈丒丕() { }

	private void 丘一丅丌丑上丆上业() { }

	private void 业上且下丑丅丛专七() { }

	private void 业丟与丕丐万丛与丁() { }

	private void 丛丁一不丑丘丞丅丙(List<丟丅下世丗丏丛丅与> 一丂且丏丞三丄且与) { }

	internal static void 丛丄丏不丘丘业丛丁(丒三丘不丑专丗丞业 丅丁丐丘丕上丌丞丌, Action 丗丄丟丟丒丄丏丙三) { }

	private void 丛丗丈丘上丟丟专丞(UILabel 七万丆东丒丂丐丈丂) { }

	private void 丛世丕丕丑丒且专专() { }

	private void 东不丗丄丞丞丁下上() { }

	private void 东世与丒且丅且不丒(string 丏丏丆丂丒一万世丆) { }

	private void 东丝三丑丝丙丟丈下() { }

	private void 丝丙一丁丗七万丁下(bool 丒丂丐丘丂三丅丐丕) { }

	private void 丟一七丙下丞不上丂() { }

	private bool 丟丈世丞丏丒丟专丈() { }

}
