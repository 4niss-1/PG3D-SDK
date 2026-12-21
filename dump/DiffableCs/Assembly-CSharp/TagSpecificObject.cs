//Type is in global namespace

internal sealed class TagSpecificObject
{
	internal class Entry
	{
		public string tag; //Field offset: 0x10
		public 丂丑丄下一丕三七上 compareMethod; //Field offset: 0x18
		public bool inverseCompareResult; //Field offset: 0x1C
		public GameObject gameObject; //Field offset: 0x20

		public Entry() { }

	}

	internal class EntryV2
	{
		public List<String> tags; //Field offset: 0x10
		public 丄万丒丄丝丒丂丁业 compareMethod; //Field offset: 0x18
		public bool inverseCompareResult; //Field offset: 0x1C
		public List<GameObject> gameObjects; //Field offset: 0x20

		public EntryV2() { }

	}

	public List<Entry> enties; //Field offset: 0x10
	public List<EntryV2> entiesV2; //Field offset: 0x18

	public TagSpecificObject() { }

	internal int 三丙丈丈丕且丒丆丙() { }

	internal void 丌不丁丏丂丟不丌下() { }

	internal void 丘丅业丅不丑丟丗丟(上丛丐不丗三世与丑 丄上丆丐东丛与丈丅) { }

}
