//Type is in global namespace

public sealed class PhotonEventAgent : MonoBehaviour
{
	internal class EventObject
	{
		public PhotonEventBehaviour eventObject; //Field offset: 0x10
		public byte networkID; //Field offset: 0x18

		public EventObject() { }

	}

	public List<EventObject> eventObjects; //Field offset: 0x20
	public Dictionary<Byte, PhotonEventBehaviour> eventBehaviourByID; //Field offset: 0x28
	public byte eventCode; //Field offset: 0x30
	private Object[] 丁丏丞丆丒下与世且; //Field offset: 0x38
	private Int32[] 下下丙丐丆专丙丟下; //Field offset: 0x40

	public PhotonEventAgent() { }

	internal void Awake() { }

	internal void OnDestroy() { }

	private void 七与丟丆丂丙丙不丐() { }

	internal void 丆专丑丛丗上丌丒与(byte 丁丞东专下丘上下专, byte 专丆丅丑丟丙三丞业, ReceiverGroup 丆丂丟专丙丛丄丂丘, bool 丑丂专丌下与丅三且, bool 下丌丅下丝丅万丅丁, Object[] 七丅专丝丞丐丂东丌) { }

	internal void 丆专丑丛丗上丌丒与(byte 丁丞东专下丘上下专, byte 专丆丅丑丟丙三丞业, 万不丝丐丝丘丈且丌 丗丛与丝丂丟业上丗, bool 下丌丅下丝丅万丅丁, Object[] 七丅专丝丞丐丂东丌) { }

	private void 丛丝一上丛七丟世丁(byte 丄一一丁万三且万丆, object 且三专不丗不丄下丙, int 丝丟世丕丟丝一一七) { }

}
