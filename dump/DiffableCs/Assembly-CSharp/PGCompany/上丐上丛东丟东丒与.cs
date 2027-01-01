namespace PGCompany;

internal class 上丐上丛东丟东丒与
{
	internal class BuildingsDataContainer
	{
		[JsonProperty("i")]
		internal List<PlaceableItemProperties> PlaceableItems; //Field offset: 0x10
		[JsonProperty("f")]
		internal List<RootBuildingLevelData> Fort; //Field offset: 0x18
		[JsonProperty("t")]
		internal List<RootBuildingLevelData> Tank; //Field offset: 0x20
		[JsonProperty("c")]
		internal CommonData CommonData; //Field offset: 0x28
		[JsonProperty("cp")]
		internal 与丟丂丌不七专丗丝 CustomProperties; //Field offset: 0x30

		public BuildingsDataContainer() { }

	}

	internal class CommonData
	{
		[JsonConverter(typeof(丌丆丄万不丅三一七))]
		[JsonProperty("us")]
		internal 丅万丟丂丆丙且一丂 UpgradeSpeedUpPrice; //Field offset: 0x10

		public CommonData() { }

	}

	internal class RootBuildingLevelData
	{
		[JsonConverter(typeof(丞丌丞丛一丄丟丕不))]
		[JsonProperty("p")]
		internal 丝且世丝丐业丏丂丟 pointsForThisLevel; //Field offset: 0x10
		[JsonConverter(typeof(丞丌丞丛一丄丟丕不))]
		[JsonProperty("e")]
		internal 丝且世丝丐业丏丂丟 buldEnergy; //Field offset: 0x18
		[JsonConverter(typeof(丞丌丞丛一丄丟丕不))]
		[JsonProperty("s")]
		internal 丝且世丝丐业丏丂丟 buldSlots; //Field offset: 0x20

		public RootBuildingLevelData() { }

	}

	internal class 与丟丂丌不七专丗丝
	{
		[JsonProperty("HPGenerator")]
		internal List<float> HPGenerator; //Field offset: 0x10
		[JsonProperty("HPFortGateObject")]
		internal List<float> HPFortGateObject; //Field offset: 0x18
		[JsonProperty("HPFortChestObject")]
		internal List<float> HPFortChestObject; //Field offset: 0x20
		[JsonProperty("HPClanTankBase")]
		internal List<float> HPClanTankBase; //Field offset: 0x28
		[JsonProperty("MobHPCoeff")]
		internal List<float> MobHPCoeff; //Field offset: 0x30
		[JsonProperty("MobDMGCoeff")]
		internal List<float> MobDMGCoeff; //Field offset: 0x38

		public 与丟丂丌不七专丗丝() { }

	}


	public 上丐上丛东丟东丒与() { }

}
