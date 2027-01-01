//Type is in global namespace

internal sealed class TagSpecificObject
{
	public class Entry
	{
		public string tag; //Field offset: 0x10
		public 上七丟丟丗与丗丘丏 compareMethod; //Field offset: 0x18
		public bool inverseCompareResult; //Field offset: 0x1C
		public GameObject gameObject; //Field offset: 0x20

		public Entry() { }

	}

	public class EntryV2
	{
		public List<string> tags; //Field offset: 0x10
		public 丐丗东丛丑丒丙丅丐 compareMethod; //Field offset: 0x18
		public bool inverseCompareResult; //Field offset: 0x1C
		public List<GameObject> gameObjects; //Field offset: 0x20

		public EntryV2() { }

	}

	public List<Entry> enties; //Field offset: 0x10
	public List<EntryV2> entiesV2; //Field offset: 0x18

	public TagSpecificObject() { }

	internal void 丅丞与业世七丂万丂(丒丒下东上业丄丌不 丟下世世万丏丘丂丘) { }

	internal void 丆业丆丛且丄东丛丑() { }

	internal int 下上丝东丈丂丌丞七() { }

}
