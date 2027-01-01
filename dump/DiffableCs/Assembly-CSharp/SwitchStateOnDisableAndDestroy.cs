//Type is in global namespace

internal class SwitchStateOnDisableAndDestroy : PGBehaviour
{
	[SerializeField]
	private List<GameObject> _objectsToActivateOnDisable; //Field offset: 0x50
	[SerializeField]
	private List<GameObject> _objectsToDeactivateOnDisable; //Field offset: 0x58
	[SerializeField]
	private List<Behaviour> _componentsToActivateOnDisable; //Field offset: 0x60
	[SerializeField]
	private List<Behaviour> _componentsToDeactivateOnDisable; //Field offset: 0x68
	[SerializeField]
	[Space(10)]
	private List<GameObject> _objectsToActivateOnDestroy; //Field offset: 0x70
	[SerializeField]
	private List<GameObject> _objectsToDeactivateOnDestroy; //Field offset: 0x78
	[SerializeField]
	private List<Behaviour> _componentsToActivateOnDestroy; //Field offset: 0x80
	[SerializeField]
	private List<Behaviour> _componentsToDeactivateOnDestroy; //Field offset: 0x88

	public SwitchStateOnDisableAndDestroy() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void 业万东不下丂丘三专(List<GameObject> 丘丂丐丕丄三下不一, bool 下上丞丐专三丁三丕) { }

	private void 丝一丄丝丗丏专丟丑(List<Behaviour> 丑丐丘丅丞丗下七丄, bool 下上丞丐专三丁三丕) { }

}
