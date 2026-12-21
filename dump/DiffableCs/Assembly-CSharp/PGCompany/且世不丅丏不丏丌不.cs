namespace PGCompany;

[JsonConverter(typeof(StringEnumConverter))]
internal enum 且世不丅丏不丏丌不 : int
{
	None = 0,
	Upgrade = 1,
	Random = 2,
	New = 3,
}
