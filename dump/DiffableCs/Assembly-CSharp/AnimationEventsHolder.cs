//Type is in global namespace

[RequireComponent(typeof(Animation))]
public class AnimationEventsHolder : MonoBehaviour
{
	public class AnimEventsContainer
	{
		public string AnimName; //Field offset: 0x10
		public UnityEvent OnAnimStart; //Field offset: 0x18
		public UnityEvent OnAnimExit; //Field offset: 0x20

		public AnimEventsContainer(string 丐丆不丞丕东丂不一) { }

	}

	[SerializeField]
	private AnimEventsContainer[] events; //Field offset: 0x20
	[SerializeField]
	private Animation animation; //Field offset: 0x28
	private string 专业丒一丂丁丄丟丛; //Field offset: 0x30
	private string 东万丞一三丏丌丒丒; //Field offset: 0x38
	private Dictionary<string, AnimEventsContainer> 万丏丐丈丌三专丅七; //Field offset: 0x40

	public AnimationEventsHolder() { }

	private void Start() { }

	private void Update() { }

	private bool 东上丒丌丟丒且与业(out AnimEventsContainer 万丁丘三丅三丛丙世) { }

}
