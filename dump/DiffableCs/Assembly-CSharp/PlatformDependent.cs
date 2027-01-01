//Type is in global namespace

public class PlatformDependent : MonoBehaviour
{
	[SerializeField]
	[Tooltip("activate to use without graphicsHolder")]
	private bool onAwake; //Field offset: 0x20
	[SerializeField]
	[Tooltip("false = active on mobile, true = active on pc")]
	private bool invert; //Field offset: 0x21

	public PlatformDependent() { }

	public virtual void Apply(bool 丘万丝丟三丆与丆丏) { }

	private void Awake() { }

}
