//Type is in global namespace

public class FriendsInfoBoxController : MonoBehaviour
{
	private enum 丐丝业丅与丝丄丞业
	{
		infoWindow = 0,
		processDataWindow = 1,
		blockClick = 2,
		None = 3,
	}

	private 丐丝业丅与丝丄丞业 丅丘丕丘丛丕丟七一; //Field offset: 0x20
	public UIWidget background; //Field offset: 0x28
	[Header("Info box")]
	public UIWidget infoBoxContainer; //Field offset: 0x30
	public UILabel infoBoxLabel; //Field offset: 0x38
	[Header("Processing data box")]
	public UIWidget processindDataBoxContainer; //Field offset: 0x40
	public UILabel processingDataBoxLabel; //Field offset: 0x48

	public FriendsInfoBoxController() { }

	public void Hide() { }

	public void OnClickExitButton() { }

	private void OnDestroy() { }

	public void SetBlockClickState() { }

	public void ShowInfoBox(string 丄七丏丝万万丈三且) { }

	public void ShowProcessingDataBox() { }

	private void Start() { }

	private void 丌与丈丙丏丝丒丁七() { }

}
