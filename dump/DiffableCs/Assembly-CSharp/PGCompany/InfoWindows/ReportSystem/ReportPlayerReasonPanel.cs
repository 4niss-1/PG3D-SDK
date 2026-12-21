namespace PGCompany.InfoWindows.ReportSystem;

internal sealed class ReportPlayerReasonPanel : MonoBehaviour
{
	private class Data
	{
		public 与丆三丗丑三七下丙 type; //Field offset: 0x10
		public string key; //Field offset: 0x18
		public Color color; //Field offset: 0x20

		public Data() { }

	}

	[CompilerGenerated]
	private sealed class 丈丏丏丐东丝七丄丄
	{
		public Action onClosePanel; //Field offset: 0x10

		public 丈丏丏丐东丝七丄丄() { }

		internal void 丛丑丂丘且丞东丌丄(object _, EventArgs _) { }

	}

	private enum 与丆三丗丑三七下丙 : int
	{
		None = 0,
		Choose = 1,
		Submit = 2,
	}

	[CompilerGenerated]
	private sealed class 丙丗丌东丟丒且专且
	{
		public 与丆三丗丑三七下丙 type; //Field offset: 0x10

		public 丙丗丌东丟丒且专且() { }

		internal bool 丘三上丞丏业上下丏(Data x) { }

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
	private readonly List<ReportPlayerTogglePanel> 下与丝丛丗三下与丏; //Field offset: 0x70
	private string 一丐丞丝丏且丂丝丘; //Field offset: 0x78
	private Action<List`1<String>> 上丈东丈丟东丛丘丕; //Field offset: 0x80
	private bool 丅丒丟丈丗万丛丈丝; //Field offset: 0x88

	private bool 丌三丂不丙丑丂丆丒
	{
		private get { } //Length: 8
		private set { } //Length: 74
	}

	public ReportPlayerReasonPanel() { }

	public void Listen(Action<List`1<String>> 业丒丙丄丘且丞三丂, Action 世丆丈丆且丅丄丝丆) { }

	public void SetData(IReadOnlyList<丅世丗丈东丌丏丑丛> 专丌世丅丄七下丆丂, string 且丕万丗丞丌业与世, int 一丞专丁与专丈丒七) { }

	public void SetLocalisation(string 与下下一丘丕丐下下) { }

	private void 一丆丘东与丒丒丌七(bool 世东丐丒丑且业丐东) { }

	private void 万丁世丄一丟丙与丒(与丆三丗丑三七下丙 丟丆丆丐丝丙万丑且) { }

	private void 丕七丗丞丘东三下丄(IReadOnlyList<丅世丗丈东丌丏丑丛> 专丌世丅丄七下丆丂) { }

	private void 丙丅丄万丛丂上世与(bool 丏一丝丙丄丒丟下不) { }

	private void 丙东丑丑丏上丈丗世() { }

	private void 丞三丝业丌上业上且(bool 丒丂丐丘丂三丅丐丕) { }

	private bool 丟七丅丟丏丑丐丙丛() { }

}
