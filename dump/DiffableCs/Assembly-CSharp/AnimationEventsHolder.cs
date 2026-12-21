//Type is in global namespace

[RequireComponent(typeof(Animation))]
public class AnimationEventsHolder : MonoBehaviour
{
	internal class AnimEventsContainer
	{
		public string AnimName; //Field offset: 0x10
		public UnityEvent OnAnimStart; //Field offset: 0x18
		public UnityEvent OnAnimExit; //Field offset: 0x20

		public AnimEventsContainer(string 丆万丘丑七专丆七且) { }

	}

	[SerializeField]
	private AnimEventsContainer[] events; //Field offset: 0x20
	[SerializeField]
	private Animation animation; //Field offset: 0x28
	private string 丙丁丕丗专万不丑业; //Field offset: 0x30
	private string 业万丁且下丂丅丆业; //Field offset: 0x38
	private Dictionary<String, AnimEventsContainer> 三丏丑丐丄丒丙丅丟; //Field offset: 0x40

	public AnimationEventsHolder() { }

	private void Start() { }

	private void Update() { }

	private bool 丒丕业丝丒丙丘丗丝(out AnimEventsContainer 丁丆丑丝丟丑丄丞丒) { }

}
