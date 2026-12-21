namespace PGCompany;

internal class 丛且一专丁丄丈丂且
{
	public class BuildingsDataContainer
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
		internal 丞下丌丆与丞且东丝 CustomProperties; //Field offset: 0x30

		public BuildingsDataContainer() { }

	}

	public class CommonData
	{
		[JsonConverter(typeof(三丈丕下丗丗丝丆不))]
		[JsonProperty("us")]
		internal 七丗丛丁丗与三不万 UpgradeSpeedUpPrice; //Field offset: 0x10

		public CommonData() { }

	}

	public class RootBuildingLevelData
	{
		[JsonConverter(typeof(三上丆丌丙三丙丛万))]
		[JsonProperty("p")]
		internal 丅丂丈丄丆丟专丟万 pointsForThisLevel; //Field offset: 0x10
		[JsonConverter(typeof(三上丆丌丙三丙丛万))]
		[JsonProperty("e")]
		internal 丅丂丈丄丆丟专丟万 buldEnergy; //Field offset: 0x18
		[JsonConverter(typeof(三上丆丌丙三丙丛万))]
		[JsonProperty("s")]
		internal 丅丂丈丄丆丟专丟万 buldSlots; //Field offset: 0x20

		public RootBuildingLevelData() { }

	}

	public class 丞下丌丆与丞且东丝
	{
		[JsonProperty("HPGenerator")]
		internal List<Single> HPGenerator; //Field offset: 0x10
		[JsonProperty("HPFortGateObject")]
		internal List<Single> HPFortGateObject; //Field offset: 0x18
		[JsonProperty("HPFortChestObject")]
		internal List<Single> HPFortChestObject; //Field offset: 0x20
		[JsonProperty("HPClanTankBase")]
		internal List<Single> HPClanTankBase; //Field offset: 0x28
		[JsonProperty("MobHPCoeff")]
		internal List<Single> MobHPCoeff; //Field offset: 0x30
		[JsonProperty("MobDMGCoeff")]
		internal List<Single> MobDMGCoeff; //Field offset: 0x38

		public 丞下丌丆与丞且东丝() { }

	}


	public 丛且一专丁丄丈丂且() { }

}
