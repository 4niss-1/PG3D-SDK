namespace PGCompany.InfoWindows.ReportSystem;

internal sealed class ReportPlayerHeaderPanel : MonoBehaviour
{
	[SerializeField]
	private UILabel playerNameLabel; //Field offset: 0x20
	[SerializeField]
	private ButtonHandler cheatingButton; //Field offset: 0x28
	[SerializeField]
	private ButtonHandler inappropriateButton; //Field offset: 0x30
	[SerializeField]
	private ButtonHandler cancelButton; //Field offset: 0x38
	[SerializeField]
	private ReportPlayerReasonPanel reportPlayerReasonPanel; //Field offset: 0x40
	private IReadOnlyList<丄丛丕丂东丟丅且万> 丄丑丆丒与丌丟丄不; //Field offset: 0x48
	private IReadOnlyList<丄丛丕丂东丟丅且万> 丞丙丐丙丕且丟丒丂; //Field offset: 0x50
	private Func<丒上七一丑丄丁丕三, bool> 丝丁丟东丅丒丄丄一; //Field offset: 0x58
	private Action<List<string>> 且不下且一丆丘丏万; //Field offset: 0x60
	private int 丘丑丝丗丏且丑丏丕; //Field offset: 0x68
	private Action 下丈一一世丙丌丈专; //Field offset: 0x70

	public ReportPlayerHeaderPanel() { }

	public void OnEnable() { }

	public void SetInitialData(IReadOnlyList<丄丛丕丂东丟丅且万> 丈丟丟专专丙丁丛丘, IReadOnlyList<丄丛丕丂东丟丅且万> 丘万丆丝丌丟丐丂不, Func<丒上七一丑丄丁丕三, bool> 丄东丌一丞万丙世与, Action<List<string>> 丞丌万万丒丁丄丕丄, Action 上丈丑丅丆丛丂三丒) { }

	public void SetLocalization(string 丗不且丂丝七三三丘) { }

	public void SetReportLeftCount(int 世丄业丞业丑下与丌) { }

	private void 一丁丁丞丗专与专丒() { }

	private void 一与且与丈丈丛丙丕(List<string> 且丈丈丗丁与下东东) { }

	private void 万丞丑丘丞与丙世与(丒上七一丑丄丁丕三 丂丝丄万丕丕丂丑丞, IReadOnlyList<丄丛丕丂东丟丅且万> 七上业丄丙七三丏下) { }

	private void 三丂丝丆一东丄丁丁(object 丝一丗丂万丂下七丂, EventArgs 上丙丈下丆丞丕世丒) { }

	private void 世一丌三丅丙丅七万(object 丝一丗丂万丂下七丂, EventArgs 上丙丈下丆丞丕世丒) { }

	[CompilerGenerated]
	private void 丝丙三丅丌丆丙业丅(object 丝一丗丂万丂下七丂, EventArgs 丝一丗丂万丂下七丂) { }

}
