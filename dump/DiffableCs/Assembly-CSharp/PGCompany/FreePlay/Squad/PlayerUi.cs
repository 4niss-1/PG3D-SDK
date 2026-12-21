namespace PGCompany.FreePlay.Squad;

public class PlayerUi : PGBehaviour
{
	[SerializeField]
	private UILabel _nick; //Field offset: 0x50
	[SerializeField]
	private GameObject _myPlayerContainer; //Field offset: 0x58
	[SerializeField]
	private GameObject _inMySquadContainer; //Field offset: 0x60
	[SerializeField]
	private GameObject _inOtherSquadContainer; //Field offset: 0x68
	[SerializeField]
	private GameObject _inviteSentAndNoResponseContainer; //Field offset: 0x70
	[SerializeField]
	private GameObject _canInviteContainer; //Field offset: 0x78
	[SerializeField]
	private GameObject _tooFarContainer; //Field offset: 0x80
	private string 丐丕丂丛与上丏丕下; //Field offset: 0x88
	public Action<String> InviteClicked; //Field offset: 0x90

	public PlayerUi() { }

	public void DisableAllStates() { }

	public void SetCanInvite() { }

	public void SetData(string 丝丑七丌万丁丆七丏) { }

	public void SetInMySquad() { }

	public void SetInOtherSquad() { }

	public void SetInviteSent() { }

	public void SetMyPlayer() { }

	public void SetName(string 且丕万丗丞丌业与世) { }

	public void SetTooFar() { }

	public void U_InviteClicked() { }

}
