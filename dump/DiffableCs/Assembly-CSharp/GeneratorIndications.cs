//Type is in global namespace

internal sealed class GeneratorIndications : PGBehaviour
{
	private class GeneratorPoints
	{
		public string point; //Field offset: 0x10
		public WorldPosIndicatonItem_Filling indicator; //Field offset: 0x18
		public FortDamageableGenerator currentActivateGenerate; //Field offset: 0x20
		public List<FortDamageableGenerator> listGenerators; //Field offset: 0x28

		public GeneratorPoints() { }

	}

	private class 不丗丗丁丗且不下丂
	{
		public DamageableObject 三业丂三三与丛丐丑; //Field offset: 0x10
		public WorldPosIndicatonItem_Filling 且丄丁丗三七丂丈丄; //Field offset: 0x18
		public string 丏丐丈丘上丛东丟不; //Field offset: 0x20
		public string 丂丙上丛万丄世丏丝; //Field offset: 0x28
		public float 丂丗七业丕丈丒丞业; //Field offset: 0x30
		public bool 丌丌下丛丅丐下丕丆; //Field offset: 0x34
		public bool 七丛业丌与与丄丝丅; //Field offset: 0x35
		public float 丐一丒专万丑上不丄; //Field offset: 0x38

		public 不丗丗丁丗且不下丂() { }

	}

	private Color 丒丁丆丁且丞下上万; //Field offset: 0x50
	private Color 丌丆丗丙专丄东与丕; //Field offset: 0x60
	[SerializeField]
	private List<GeneratorPoints> _listGeneratorPoints; //Field offset: 0x70
	private bool 丑丅不下丂丐丕丂丙; //Field offset: 0x78
	private List<不丗丗丁丗且不下丂> 一东不丙丘且且丆丐; //Field offset: 0x80
	[SerializeField]
	private float deleyTimeChangeColor; //Field offset: 0x88
	[SerializeField]
	private float timeToHidePoint; //Field offset: 0x8C

	public GeneratorIndications() { }

	private void Awake() { }

	private void OnDestroy() { }

	private void Update() { }

	private void 一东丏万万丝丈丘世(DamageableObject 不丝与丄丅世与万丗, WorldPosIndicatonItem_Filling 丞丏业丛与丁丙世丘, string 丟上下不一业东万上, string 丂丙上丛万丄世丏丝) { }

	private void 丅丙丒丁业丐一丗丞() { }

	private void 丌不丞一丛万丙丛丏() { }

	private void 丏丁丂且丄丞丏丂丄() { }

	private void 且丗下丄且丁丟下万(DamageableObject 三业丂三三与丛丐丑) { }

	private void 世业丅丏丁丙丆丏东() { }

	private void 东丙下万丈丈一上丕(DamageableObject 三业丂三三与丛丐丑) { }

}
