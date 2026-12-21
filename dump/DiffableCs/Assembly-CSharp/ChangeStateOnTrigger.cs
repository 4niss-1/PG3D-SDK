//Type is in global namespace

public class ChangeStateOnTrigger : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<GameObject> <>9__8_0; //Field offset: 0x8
		public static Action<Behaviour> <>9__8_1; //Field offset: 0x10
		public static Action<Behaviour> <>9__8_2; //Field offset: 0x18
		public static Action<GameObject> <>9__9_0; //Field offset: 0x20
		public static Action<GameObject> <>9__9_1; //Field offset: 0x28
		public static Action<Behaviour> <>9__9_2; //Field offset: 0x30
		public static Action<Behaviour> <>9__9_3; //Field offset: 0x38

		private static <>c() { }

		public <>c() { }

		internal void 丂丆丏丒丄东丙丂丙(GameObject x) { }

		internal void 不不七丗丆一专丌丕(Behaviour x) { }

		internal void 与丁丛丄丆上丛丘三(Behaviour x) { }

		internal void 且七一丄且丁东上丗(Behaviour x) { }

		internal void 丙丏一专且七世丘丟(GameObject x) { }

		internal void 业丗丞东三丕丐业丑(GameObject x) { }

		internal void 业业丁丈丝丁三丂丗(Behaviour x) { }

	}

	[SerializeField]
	private List<GameObject> _objectsToActivateOnEnter; //Field offset: 0x20
	[SerializeField]
	private List<GameObject> _objectsToDeactivateOnEnter; //Field offset: 0x28
	[SerializeField]
	private List<Behaviour> _componentsToActivateOnEnter; //Field offset: 0x30
	[SerializeField]
	private List<Behaviour> _componentsToDeactivateOnEnter; //Field offset: 0x38
	[SerializeField]
	[Space(10)]
	private List<GameObject> _objectsToActivateOnExit; //Field offset: 0x40
	[SerializeField]
	private List<GameObject> _objectsToDeactivateOnExit; //Field offset: 0x48
	[SerializeField]
	private List<Behaviour> _componentsToActivateOnExit; //Field offset: 0x50
	[SerializeField]
	private List<Behaviour> _componentsToDeactivateOnExit; //Field offset: 0x58

	public ChangeStateOnTrigger() { }

	private void OnTriggerEnter(Collider 专世丅世且三东丟丏) { }

	private void OnTriggerExit(Collider 专世丅世且三东丟丏) { }

}
