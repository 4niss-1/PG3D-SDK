namespace PGCompany.Samustai.Misc;

public class PlatformUIComponentsActivator : MonoBehaviour
{
	[SerializeField]
	[Tooltip("Components to deactivate on non-mobile platforms")]
	private UIBasicSprite[] _uiComponents; //Field offset: 0x20
	private bool 世丆业且丛东丌万丐; //Field offset: 0x28

	public PlatformUIComponentsActivator() { }

	private void Awake() { }

}
