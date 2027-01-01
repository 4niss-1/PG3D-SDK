namespace Rilisoft;

internal class InAppBonusLobbyTopView : InAppBonusLobbyViewBase
{
	[Header("Common")]
	[SerializeField]
	private GameObject _badge; //Field offset: 0x30
	[SerializeField]
	private GameObject _eventSpinAvailableOfferWall; //Field offset: 0x38
	[SerializeField]
	private GameObject actionDependingObjectsHolder; //Field offset: 0x40
	private InAppBonusLobbyButtonDependingObject 专三专丁丐丐丘丒丝; //Field offset: 0x48
	[SerializeField]
	private MultButton multButton; //Field offset: 0x50
	[SerializeField]
	private InAppBonusLobbyButtonDependingObject _offerwallObj; //Field offset: 0x58
	[Header("[ base ]")]
	[SerializeField]
	private UILabel _timeLeftLabel; //Field offset: 0x60
	[SerializeField]
	private InAppBonusLobbyButtonDependingObject _vipObj; //Field offset: 0x68

	public InAppBonusLobbyTopView() { }

	public override void Interact() { }

	private void OnClick() { }

	public override void UpdateView(bool 三丌丛丙业万丁不丒 = false) { }

	protected override void 下丛上专丆且丗万丕() { }

}
