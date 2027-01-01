namespace PGCompany;

internal static class GrayzoneDetector
{
	private static readonly HashSet<SystemLanguage> GrayzoneLanguages; //Field offset: 0x0
	private const string UnresolvedTimeZoneId; //Field offset: 0x0
	private const string LogPrefix; //Field offset: 0x0
	private static readonly HashSet<string> GrayzoneRegions; //Field offset: 0x8
	private static readonly HashSet<string> GrayzoneTimeZones; //Field offset: 0x10
	private static readonly HashSet<string> GrayzoneWindowsTimeZones; //Field offset: 0x18
	private static Nullable<bool> _isGrayzone; //Field offset: 0x20

	internal static bool IsGrayzone
	{
		 get { } //Length: 1242
	}

	private static GrayzoneDetector() { }

	internal static bool get_IsGrayzone() { }

	private static string GetRegionCode() { }

	private static string GetTimeZoneId() { }

	private static bool HasGrayzoneLanguage() { }

	private static bool HasGrayzoneRegion() { }

	private static bool HasGrayzoneTimeZone() { }

}
