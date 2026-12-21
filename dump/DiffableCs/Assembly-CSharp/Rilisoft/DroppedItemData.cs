namespace Rilisoft;

public class DroppedItemData
{
	[SerializeField]
	public int ChestId; //Field offset: 0x10
	[SerializeField]
	public int ContainerId; //Field offset: 0x14
	[SerializeField]
	public string EventId; //Field offset: 0x18
	[SerializeField]
	public bool IsFreeSpin; //Field offset: 0x20
	[SerializeField]
	public GameEventItemData ItemData; //Field offset: 0x28
	[SerializeField]
	public 世丑专丞丆世与东且 DropCategory; //Field offset: 0x30
	[JsonProperty("g")]
	[SerializeField]
	public bool IsGuaranteed; //Field offset: 0x34

	public DroppedItemData() { }

	public virtual string ToString() { }

	public GameEventItem 丆丈东万丘与不丂与() { }

	public void 万下丈丈丈丕丒七与(GameEventItemData 丝丑丙与上不万丈七, 丑一丞丏丁万丁一丟 丕七丏丞丕丏业丗万, GameEventItemContainer 丈专丂七专丑业与丈, 业丕丆三丁丏丒且丒 丒丐一世丁不与专万, bool 丏七七与专三丕丞业) { }

	public 业丕丆三丁丏丒且丒 丌且丏丌丝不丆丅上() { }

	public GameEventItemContainer 丑东三丞且丝丛丑七() { }

	[CompilerGenerated]
	private bool 丒丆丁丈与丗七七下(GameEventItem 一丌万丈丝丗不丕丞) { }

	[CompilerGenerated]
	private bool 丒丒丑与丗丈丛不与(GameEventItemContainer 丏丝业丗东下丁且七) { }

	[CompilerGenerated]
	private bool 丙下东下不丛丘万丛(丑一丞丏丁万丁一丟 丏丝业丗东下丁且七) { }

	[CompilerGenerated]
	private bool 业三一下与世万丞丒(GameEventItem 一丌万丈丝丗不丕丞) { }

}
