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
	private IReadOnlyList<丅世丗丈东丌丏丑丛> 万丟不丏下且下与丝; //Field offset: 0x48
	private IReadOnlyList<丅世丗丈东丌丏丑丛> 丒丌丌丙丌丈丕丅丒; //Field offset: 0x50
	private Func<一丞丈丁专丌一与丆, Boolean> 丅丅丏丄与且丏与三; //Field offset: 0x58
	private Action<List`1<String>> 上丈东丈丟东丛丘丕; //Field offset: 0x60
	private int 且丛丈丄丟丆丄下与; //Field offset: 0x68
	private Action 丘且丑丟丂丟专专且; //Field offset: 0x70

	public ReportPlayerHeaderPanel() { }

	public void OnEnable() { }

	public void SetInitialData(IReadOnlyList<丅世丗丈东丌丏丑丛> 专丌世丅丄七下丆丂, IReadOnlyList<丅世丗丈东丌丏丑丛> 且下丁丟丟下丏不丂, Func<一丞丈丁专丌一与丆, Boolean> 一三丗下世丞丑丄丘, Action<List`1<String>> 业丒丙丄丘且丞三丂, Action 丐丞一丝世上丟世丟) { }

	public void SetLocalization(string 且丕万丗丞丌业与世) { }

	public void SetReportLeftCount(int 丟丂七丄丈丅丛东下) { }

	private void 丈丌丙丏丞七丑丑业(object 三丝丈一东丒丄丆世, EventArgs 世与丄不丕上世丄丆) { }

	[CompilerGenerated]
	private void 丑丄丘专丞丅丐东万(object 三丝丈一东丒丄丆世, EventArgs 三丝丈一东丒丄丆世) { }

	private void 专丂丞丛丏丞丅丆丛() { }

	private void 且丘专万丝丗丄丞丝(object 三丝丈一东丒丄丆世, EventArgs 世与丄不丕上世丄丆) { }

	private void 丙丆上丆丏丑七不丙(一丞丈丁专丌一与丆 不丁丁丏丑丒丙东丗, IReadOnlyList<丅世丗丈东丌丏丑丛> 业丑丞世丝丟丞丂丕) { }

	private void 丟丘丙丄丐丗丙专东(List<String> 下丌丏丅丙业丛丄丆) { }

}
