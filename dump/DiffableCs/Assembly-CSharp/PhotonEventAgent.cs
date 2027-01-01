//Type is in global namespace

public sealed class PhotonEventAgent : MonoBehaviour
{
	public class EventObject
	{
		public PhotonEventBehaviour eventObject; //Field offset: 0x10
		public byte networkID; //Field offset: 0x18

		public EventObject() { }

	}

	public List<EventObject> eventObjects; //Field offset: 0x20
	public Dictionary<byte, PhotonEventBehaviour> eventBehaviourByID; //Field offset: 0x28
	public byte eventCode; //Field offset: 0x30
	private object[] 丒丟丌丂丏与丂丘万; //Field offset: 0x38
	private int[] 丄丌不丝业丄丛不丘; //Field offset: 0x40

	public PhotonEventAgent() { }

	internal void Awake() { }

	internal void OnDestroy() { }

	private void 丆丅丆丆丁世丞丞三(byte 丅七上丝丑下世丁与, object 丒丑丐丐丙三丙丐丅, int 下丈丙丐上世专专下) { }

	internal void 且丏业业丗丆丞三丛(byte 丆丑丟丛丛丐丐丐东, byte 丈三丞丌下丕与丄不, ReceiverGroup 丕与丄丛不丈丘世丙, bool 丒下丅丄丏东丛丙丁, bool 与丟丈丗七丂东丝万, object[] 世与三丘丏丟上专业) { }

	internal void 且丏业业丗丆丞三丛(byte 丆丑丟丛丛丐丐丐东, byte 丈三丞丌下丕与丄不, 东丌不丁万万万丒七 世丐不世不东万丘丈, bool 与丟丈丗七丂东丝万, object[] 世与三丘丏丟上专业) { }

	private void 丙不丏丕丂七丕三世() { }

}
