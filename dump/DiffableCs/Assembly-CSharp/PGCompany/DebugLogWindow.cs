namespace PGCompany;

internal sealed class DebugLogWindow : BaseDebugWindow
{
	[SerializeField]
	internal LogFullInfoWindow fullInfoWindow; //Field offset: 0x50
	[SerializeField]
	internal UIButton[] buttonsForSetActiveVisible; //Field offset: 0x58
	[SerializeField]
	internal UISprite panel; //Field offset: 0x60
	[SerializeField]
	internal UISprite connectionStatus; //Field offset: 0x68
	[SerializeField]
	internal UISprite visibleButton; //Field offset: 0x70
	[SerializeField]
	internal UIInput findInput; //Field offset: 0x78
	[SerializeField]
	private DynamicStringWrapGrid _openWarLogGrid; //Field offset: 0x80
	[SerializeField]
	private UIScrollView scrollView; //Field offset: 0x88
	[SerializeField]
	private DynamicWrapScrollBar wrapScrollBar; //Field offset: 0x90
	private GameObject 丞丗丟丝丒七丆业且; //Field offset: 0x98
	private BoxCollider 丈丒丘丒且且东一业; //Field offset: 0xA0
	private int 七丛世丞丐专丂业丅; //Field offset: 0xA8
	private float[] 东丞丙丁丗丌丟丝丏; //Field offset: 0xB0
	private string 东万丂丗丙丏七丏上; //Field offset: 0xB8
	internal IList<string> 且专业不丏丕丈丏丑; //Field offset: 0xC0
	internal IList<string> 丁丑且丂不万丂丁与; //Field offset: 0xC8
	internal List<与专上丏丗与丙上不> 丆丟一丁丘丌丆丝丝; //Field offset: 0xD0
	internal List<与专上丏丗与丙上不> 且丞丒丙丝丞丂与丐; //Field offset: 0xD8
	private bool 与丏丏东丟丕丂丟丘; //Field offset: 0xE0
	private bool 万丗丞丁丛七一丄且; //Field offset: 0xE1
	private bool 丘丂三丙丟丄一丂丁; //Field offset: 0xE2

	internal LogFullInfoWindow 万丂上三丛丏丁且东
	{
		 get { } //Length: 333
	}

	public DebugLogWindow() { }

	public void Clear() { }

	public void CollapsePanel() { }

	public void ExpandPanel() { }

	public void Find() { }

	private void LateUpdate() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void OpenFullInfoWindow(int 丒丐丑万丝丗七丕丑) { }

	public void SetVisability() { }

	internal void 下丄与且专丕丈丂丌(Color 一丁专丄丑专丄七丐) { }

	internal void 丑丘丑丟丒且丐丆丆() { }

	private void 专丌丟且世丟世丝丙(bool 丙世丗业丏上且与且) { }

	internal LogFullInfoWindow 丗丛丘丌东丁业丝丐() { }

	internal void 东七东丘丈丂东丌且(与专上丏丗与丙上不 世业东丏三七丂丂丈) { }

}
