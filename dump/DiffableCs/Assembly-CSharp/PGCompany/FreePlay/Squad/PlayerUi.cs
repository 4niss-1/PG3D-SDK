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
	private string 且丒且三不一丞业世; //Field offset: 0x88
	public Action<string> InviteClicked; //Field offset: 0x90

	public PlayerUi() { }

	public void DisableAllStates() { }

	public void SetCanInvite() { }

	public void SetData(string 专业丙东丑七万且丕) { }

	public void SetInMySquad() { }

	public void SetInOtherSquad() { }

	public void SetInviteSent() { }

	public void SetMyPlayer() { }

	public void SetName(string 丗不且丂丝七三三丘) { }

	public void SetTooFar() { }

	public void U_InviteClicked() { }

}
