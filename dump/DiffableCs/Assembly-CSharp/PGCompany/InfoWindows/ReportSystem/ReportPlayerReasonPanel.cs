namespace PGCompany.InfoWindows.ReportSystem;

internal sealed class ReportPlayerReasonPanel : MonoBehaviour
{
	private class Data
	{
		public 万丗丑东丐与丟下业 type; //Field offset: 0x10
		public string key; //Field offset: 0x18
		public Color color; //Field offset: 0x20

		public Data() { }

	}

	private enum 万丗丑东丐与丟下业
	{
		None = 0,
		Choose = 1,
		Submit = 2,
	}

	[CompilerGenerated]
	private sealed class 丘丕万丟丞丁三丁下
	{
		public Action onClosePanel; //Field offset: 0x10

		public 丘丕万丟丞丁三丁下() { }

		internal void 丅三一丄三丄丄丏丈(object _, EventArgs _) { }

	}

	[CompilerGenerated]
	private sealed class 丝丒丗丆一东丄万丁
	{
		public 万丗丑东丐与丟下业 type; //Field offset: 0x10

		public 丝丒丗丆一东丄万丁() { }

		internal bool 丕丏且丂丕上业与丛(Data x) { }

	}

	[SerializeField]
	private UILabel playerNameLabel; //Field offset: 0x20
	[SerializeField]
	private UILabel reportLeftCountLabel; //Field offset: 0x28
	[SerializeField]
	private UILabel descriptionLabel; //Field offset: 0x30
	[SerializeField]
	private ButtonHandler closeButton; //Field offset: 0x38
	[SerializeField]
	private UIButton reportButton; //Field offset: 0x40
	[SerializeField]
	private GameObject lockReport; //Field offset: 0x48
	[SerializeField]
	private UIScrollBar scrollBar; //Field offset: 0x50
	[SerializeField]
	private WidgetLayout parentLayout; //Field offset: 0x58
	[SerializeField]
	private ReportPlayerTogglePanel togglePanelTemplate; //Field offset: 0x60
	[Header("Settings")]
	[SerializeField]
	private Data[] settings; //Field offset: 0x68
	private readonly List<ReportPlayerTogglePanel> 三丞丆丌丗东且丘丟; //Field offset: 0x70
	private string 丁七丕上上业丑丈三; //Field offset: 0x78
	private Action<List<string>> 且不下且一丆丘丏万; //Field offset: 0x80
	private bool 丛丕丙一丕上专世下; //Field offset: 0x88

	private bool 丐不且丙与万丌专七
	{
		 get { } //Length: 8
		 set { } //Length: 74
	}

	public ReportPlayerReasonPanel() { }

	public void Listen(Action<List<string>> 丞丌万万丒丁丄丕丄, Action 上一丁世丏丈丐丛丞) { }

	public void SetData(IReadOnlyList<丄丛丕丂东丟丅且万> 丈丟丟专专丙丁丛丘, string 丗不且丂丝七三三丘, int 专三下三不丞丑丒丂) { }

	public void SetLocalisation(string 丘不丝丂上业丐专丝) { }

	private bool 丂丞三丈丝丕丞丛丌() { }

	private void 七丙丌三专世丝丏丒() { }

	private void 丅世丘丗东丁与一万(万丗丑东丐与丟下业 丝下专丂下与丛东丏) { }

	private void 上丄丒丝丐丘丞丁不(IReadOnlyList<丄丛丕丂东丟丅且万> 丈丟丟专专丙丁丛丘) { }

	private void 下东丂世世丙丕不世(bool 丆丗丑不丝丙丝丆丄) { }

	private void 丕专丂丗下丄且七丝(bool 不上不三七丙丒丌不) { }

	private void 丝与丂丝不丗不丂丄(bool 丁丗世下七丒丑丏丒) { }

}
