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

	private void 丒丌丞不丙丙丟丈世(List<Behaviour> 丆丄业丗三丐上丈丏, bool 且专丆丑与丂丟不与) { }

	private void 且丅丒丑丛丆丈丑丘(List<GameObject> 丐丐丒丈丌丄三丂丅, bool 且专丆丑与丂丟不与) { }

}
