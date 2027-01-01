namespace TagSystem;

public class TagSpecificComponent : MonoBehaviour, 且丁丁万丂万丒一丆
{
	public enum ActionType
	{
		None = 0,
		EnabledOnMath = 1,
		EnableIfMatch = 2,
		DisableIfMatch = 3,
	}

	public struct TagAndAction
	{
		[SerializeField]
		public List<string> Tags; //Field offset: 0x0
		[SerializeField]
		public 丐丗东丛丑丒丙丅丐 CompareMethod; //Field offset: 0x8
		[SerializeField]
		public ActionType Action; //Field offset: 0xC

		public 丒丒下东上业丄丌不 丟丕业丆丐丒上万丒() { }

	}

	[SerializeField]
	private List<TagAndAction> _actions; //Field offset: 0x20
	[SerializeField]
	public bool _stopAtAnyActionPassed; //Field offset: 0x28
	private 丒丒下东上业丄丌不 丘丝不七与丝丗丏丒; //Field offset: 0x30

	public TagSpecificComponent() { }

	public void SetupTag(丒丒下东上业丄丌不 丟下世世万丏丘丂丘) { }

	public void SetupTag(七丒丌丟丞丌丝丅世 且丕丝丘世丈三世且) { }

	private void 丄丅丑丒丝世下丏丌() { }

	private void 丌丌丟丞丈丌下丛三() { }

	private void 与一业丒与丞丁丈三() { }

	private void 与七丝东丌东丘丁丙(且丑万业下下丙万丛 丅丁丝丝丕丘丞东丈) { }

}
