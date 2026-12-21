//Type is in global namespace

public class FriendsInfoBoxController : MonoBehaviour
{
	private enum 丌一丑万丏上丟丘丞 : int
	{
		infoWindow = 0,
		processDataWindow = 1,
		blockClick = 2,
		None = 3,
	}

	private 丌一丑万丏上丟丘丞 与丑丙东三丙丛丄丝; //Field offset: 0x20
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

	public void ShowInfoBox(string 丁业丞万丌丄丘丕上) { }

	public void ShowProcessingDataBox() { }

	private void Start() { }

	private void 与世丐丕世三丟丕专() { }

}
