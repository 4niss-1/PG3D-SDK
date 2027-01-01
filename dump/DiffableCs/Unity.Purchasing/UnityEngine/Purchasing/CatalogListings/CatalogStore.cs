namespace UnityEngine.Purchasing.CatalogListings;

[JsonConverter(typeof(JsonStringStoreConverter))]
[Preserve]
internal enum CatalogStore
{
	Unknown = 0,
	Apple = 1,
	Google = 2,
	AppleMacos = 3,
	Xbox = 4,
}
