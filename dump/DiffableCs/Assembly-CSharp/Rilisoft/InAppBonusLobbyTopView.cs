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
	private InAppBonusLobbyButtonDependingObject 上丛丅丙丟万业丂丞; //Field offset: 0x48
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

	public virtual void Interact() { }

	private void OnClick() { }

	public virtual void UpdateView(bool 东三丅东丂下丐与世 = false) { }

	protected virtual void 七丒不丙七丂专丆七() { }

}
