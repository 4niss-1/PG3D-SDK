namespace TagSystem;

public class TagSpecificComponent : MonoBehaviour, 业丐丘东一丑下世上
{
	internal enum ActionType : int
	{
		None = 0,
		EnabledOnMath = 1,
		EnableIfMatch = 2,
		DisableIfMatch = 3,
	}

	internal struct TagAndAction
	{
		[SerializeField]
		public List<String> Tags; //Field offset: 0x0
		[SerializeField]
		public 丄万丒丄丝丒丂丁业 CompareMethod; //Field offset: 0x8
		[SerializeField]
		public ActionType Action; //Field offset: 0xC

		public 上丛丐不丗三世与丑 东丕一世丄丒丒七丅() { }

	}

	[SerializeField]
	private List<TagAndAction> _actions; //Field offset: 0x20
	[SerializeField]
	public bool _stopAtAnyActionPassed; //Field offset: 0x28
	private 上丛丐不丗三世与丑 丑万三万东丂丆丅丅; //Field offset: 0x30

	public TagSpecificComponent() { }

	public override void SetupTag(上丛丐不丗三世与丑 丄上丆丐东丛与丈丅) { }

	public override void SetupTag(丌且丅业不且丗丆丄 丘丝丛丌丌七丏东丗) { }

	private void 丂一三不丟专下与丗(丁世丛七丒丈丝丒丌 丏丝丆丗丈丈专专丈) { }

	private void 万丈丘丛丕丞与专丘() { }

	private void 丙丌与三丐不且丈丅() { }

	private void 丞丅丑三业东丁丂丘() { }

}
