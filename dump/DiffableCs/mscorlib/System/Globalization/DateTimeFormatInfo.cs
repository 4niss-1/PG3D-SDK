namespace System.Globalization;

public sealed class DateTimeFormatInfo : IFormatProvider, ICloneable
{
	internal class TokenHashValue
	{
		internal string tokenString; //Field offset: 0x10
		internal TokenType tokenType; //Field offset: 0x18
		internal int tokenValue; //Field offset: 0x1C

		internal TokenHashValue(string tokenString, TokenType tokenType, int tokenValue) { }

	}

	private static DateTimeFormatInfo s_invariantInfo; //Field offset: 0x0
	internal const string KoreanYearSuff; //Field offset: 0x0
	internal const string CJKDaySuff; //Field offset: 0x0
	internal const string CJKMonthSuff; //Field offset: 0x0
	internal const string CJKYearSuff; //Field offset: 0x0
	internal const string IgnorableComma; //Field offset: 0x0
	internal const string IgnorablePeriod; //Field offset: 0x0
	internal const string KoreanMonthSuff; //Field offset: 0x0
	private const string invariantTimeSeparator; //Field offset: 0x0
	private const string dateSeparatorOrTimeZoneOffset; //Field offset: 0x0
	private const int SECOND_PRIME; //Field offset: 0x0
	private const int TOKEN_HASH_SIZE; //Field offset: 0x0
	internal const DateTimeStyles InvalidDateTimeStyles; //Field offset: 0x0
	internal const string RoundtripDateTimeUnfixed; //Field offset: 0x0
	internal const string RoundtripFormat; //Field offset: 0x0
	private const string invariantDateSeparator; //Field offset: 0x0
	private const int DEFAULT_ALL_DATETIMES_SIZE; //Field offset: 0x0
	internal const string KoreanDaySuff; //Field offset: 0x0
	private const string universalSortableDateTimePattern; //Field offset: 0x0
	internal const string EnglishLangName; //Field offset: 0x0
	internal const string JapaneseLangName; //Field offset: 0x0
	internal const string KoreanLangName; //Field offset: 0x0
	internal const string ZuluName; //Field offset: 0x0
	internal const string GMTName; //Field offset: 0x0
	internal const string LocalTimeMark; //Field offset: 0x0
	internal const string KoreanHourSuff; //Field offset: 0x0
	internal const string JapaneseEraStart; //Field offset: 0x0
	internal const string CJKMinuteSuff; //Field offset: 0x0
	internal const string ChineseHourSuff; //Field offset: 0x0
	internal const string CJKHourSuff; //Field offset: 0x0
	internal const string KoreanSecondSuff; //Field offset: 0x0
	internal const string KoreanMinuteSuff; //Field offset: 0x0
	private const string rfc1123Pattern; //Field offset: 0x0
	private const string sortableDateTimePattern; //Field offset: 0x0
	internal const string CJKSecondSuff; //Field offset: 0x0
	private static readonly char[] s_monthSpaces; //Field offset: 0x8
	private static DateTimeFormatInfo s_jajpDTFI; //Field offset: 0x10
	private static DateTimeFormatInfo s_zhtwDTFI; //Field offset: 0x18
	private CultureData _cultureData; //Field offset: 0x10
	private string _name; //Field offset: 0x18
	private string _langName; //Field offset: 0x20
	private CompareInfo _compareInfo; //Field offset: 0x28
	private CultureInfo _cultureInfo; //Field offset: 0x30
	private string amDesignator; //Field offset: 0x38
	private string pmDesignator; //Field offset: 0x40
	private string dateSeparator; //Field offset: 0x48
	private string generalShortTimePattern; //Field offset: 0x50
	private string generalLongTimePattern; //Field offset: 0x58
	private string timeSeparator; //Field offset: 0x60
	private string monthDayPattern; //Field offset: 0x68
	private string dateTimeOffsetPattern; //Field offset: 0x70
	private Calendar calendar; //Field offset: 0x78
	private int firstDayOfWeek; //Field offset: 0x80
	private int calendarWeekRule; //Field offset: 0x84
	private string fullDateTimePattern; //Field offset: 0x88
	private string[] abbreviatedDayNames; //Field offset: 0x90
	private string[] m_superShortDayNames; //Field offset: 0x98
	private string[] dayNames; //Field offset: 0xA0
	private string[] abbreviatedMonthNames; //Field offset: 0xA8
	private string[] monthNames; //Field offset: 0xB0
	private string[] genitiveMonthNames; //Field offset: 0xB8
	private string[] m_genitiveAbbreviatedMonthNames; //Field offset: 0xC0
	private string[] leapYearMonthNames; //Field offset: 0xC8
	private string longDatePattern; //Field offset: 0xD0
	private string shortDatePattern; //Field offset: 0xD8
	private string yearMonthPattern; //Field offset: 0xE0
	private string longTimePattern; //Field offset: 0xE8
	private string shortTimePattern; //Field offset: 0xF0
	private string[] allYearMonthPatterns; //Field offset: 0xF8
	private string[] allShortDatePatterns; //Field offset: 0x100
	private string[] allLongDatePatterns; //Field offset: 0x108
	private string[] allShortTimePatterns; //Field offset: 0x110
	private string[] allLongTimePatterns; //Field offset: 0x118
	private string[] m_eraNames; //Field offset: 0x120
	private string[] m_abbrevEraNames; //Field offset: 0x128
	private string[] m_abbrevEnglishEraNames; //Field offset: 0x130
	private CalendarId[] optionalCalendars; //Field offset: 0x138
	internal bool _isReadOnly; //Field offset: 0x140
	private DateTimeFormatFlags formatFlags; //Field offset: 0x144
	private string _fullTimeSpanPositivePattern; //Field offset: 0x148
	private string _fullTimeSpanNegativePattern; //Field offset: 0x150
	private TokenHashValue[] _dtfiTokenHash; //Field offset: 0x158

	public string[] AbbreviatedDayNames
	{
		 get { } //Length: 140
	}

	internal string[] AbbreviatedEnglishEraNames
	{
		 get { } //Length: 118
	}

	internal string[] AbbreviatedEraNames
	{
		 get { } //Length: 118
	}

	public string[] AbbreviatedMonthNames
	{
		 get { } //Length: 140
	}

	private string[] AllLongDatePatterns
	{
		 get { } //Length: 171
	}

	private string[] AllLongTimePatterns
	{
		 get { } //Length: 160
	}

	private string[] AllShortDatePatterns
	{
		 get { } //Length: 171
	}

	private string[] AllShortTimePatterns
	{
		 get { } //Length: 160
	}

	private string[] AllYearMonthPatterns
	{
		 get { } //Length: 171
	}

	public string AMDesignator
	{
		 get { } //Length: 57
	}

	public Calendar Calendar
	{
		 get { } //Length: 5
		 set { } //Length: 1637
	}

	internal CompareInfo CompareInfo
	{
		 get { } //Length: 298
	}

	private CultureInfo Culture
	{
		 get { } //Length: 153
	}

	private string CultureName
	{
		 get { } //Length: 57
	}

	public static DateTimeFormatInfo CurrentInfo
	{
		 get { } //Length: 257
	}

	public string DateSeparator
	{
		 get { } //Length: 106
	}

	internal string DateTimeOffsetPattern
	{
		 get { } //Length: 600
	}

	public string[] DayNames
	{
		 get { } //Length: 140
	}

	internal string[] EraNames
	{
		 get { } //Length: 118
	}

	internal DateTimeFormatFlags FormatFlags
	{
		 get { } //Length: 23
	}

	public string FullDateTimePattern
	{
		 get { } //Length: 195
	}

	internal string FullTimeSpanNegativePattern
	{
		 get { } //Length: 320
	}

	internal string FullTimeSpanPositivePattern
	{
		 get { } //Length: 234
	}

	internal string GeneralLongTimePattern
	{
		 get { } //Length: 183
	}

	internal string GeneralShortTimePattern
	{
		 get { } //Length: 183
	}

	internal bool HasForceTwoDigitYears
	{
		 get { } //Length: 54
	}

	internal bool HasSpacesInDayNames
	{
		 get { } //Length: 46
	}

	internal bool HasSpacesInMonthNames
	{
		 get { } //Length: 46
	}

	internal bool HasYearMonthAdjustment
	{
		 get { } //Length: 46
	}

	public static DateTimeFormatInfo InvariantInfo
	{
		 get { } //Length: 268
	}

	public bool IsReadOnly
	{
		 get { } //Length: 141
	}

	private string LanguageName
	{
		 get { } //Length: 57
	}

	public string LongDatePattern
	{
		 get { } //Length: 84
	}

	public string LongTimePattern
	{
		 get { } //Length: 132
	}

	public string MonthDayPattern
	{
		 get { } //Length: 106
	}

	public string[] MonthGenitiveNames
	{
		 get { } //Length: 204
	}

	public string[] MonthNames
	{
		 get { } //Length: 140
	}

	private CalendarId[] OptionalCalendars
	{
		 get { } //Length: 75
	}

	public string PMDesignator
	{
		 get { } //Length: 57
	}

	public string RFC1123Pattern
	{
		 get { } //Length: 44
	}

	public string ShortDatePattern
	{
		 get { } //Length: 84
	}

	public string ShortTimePattern
	{
		 get { } //Length: 132
	}

	public string SortableDateTimePattern
	{
		 get { } //Length: 44
	}

	public string TimeSeparator
	{
		 get { } //Length: 57
	}

	private string[] UnclonedLongDatePatterns
	{
		 get { } //Length: 118
	}

	private string[] UnclonedLongTimePatterns
	{
		 get { } //Length: 75
	}

	private string[] UnclonedShortDatePatterns
	{
		 get { } //Length: 118
	}

	private string[] UnclonedShortTimePatterns
	{
		 get { } //Length: 75
	}

	private string[] UnclonedYearMonthPatterns
	{
		 get { } //Length: 118
	}

	public string UniversalSortableDateTimePattern
	{
		 get { } //Length: 44
	}

	public string YearMonthPattern
	{
		 get { } //Length: 84
	}

	private static DateTimeFormatInfo() { }

	public DateTimeFormatInfo() { }

	internal DateTimeFormatInfo(CultureData cultureData, Calendar cal) { }

	private void AddMonthNames(TokenHashValue[] temp, string monthPostfix) { }

	private void ClearTokenHashTable() { }

	public object Clone() { }

	private bool CompareStringIgnoreCaseOptimized(string string1, int offset1, int length1, string string2, int offset2, int length2) { }

	internal TokenHashValue[] CreateTokenHashTable() { }

	public string[] get_AbbreviatedDayNames() { }

	internal string[] get_AbbreviatedEnglishEraNames() { }

	internal string[] get_AbbreviatedEraNames() { }

	public string[] get_AbbreviatedMonthNames() { }

	private string[] get_AllLongDatePatterns() { }

	private string[] get_AllLongTimePatterns() { }

	private string[] get_AllShortDatePatterns() { }

	private string[] get_AllShortTimePatterns() { }

	private string[] get_AllYearMonthPatterns() { }

	public string get_AMDesignator() { }

	public Calendar get_Calendar() { }

	internal CompareInfo get_CompareInfo() { }

	private CultureInfo get_Culture() { }

	private string get_CultureName() { }

	public static DateTimeFormatInfo get_CurrentInfo() { }

	public string get_DateSeparator() { }

	internal string get_DateTimeOffsetPattern() { }

	public string[] get_DayNames() { }

	internal string[] get_EraNames() { }

	internal DateTimeFormatFlags get_FormatFlags() { }

	public string get_FullDateTimePattern() { }

	internal string get_FullTimeSpanNegativePattern() { }

	internal string get_FullTimeSpanPositivePattern() { }

	internal string get_GeneralLongTimePattern() { }

	internal string get_GeneralShortTimePattern() { }

	internal bool get_HasForceTwoDigitYears() { }

	internal bool get_HasSpacesInDayNames() { }

	internal bool get_HasSpacesInMonthNames() { }

	internal bool get_HasYearMonthAdjustment() { }

	public static DateTimeFormatInfo get_InvariantInfo() { }

	public bool get_IsReadOnly() { }

	private string get_LanguageName() { }

	public string get_LongDatePattern() { }

	public string get_LongTimePattern() { }

	public string get_MonthDayPattern() { }

	public string[] get_MonthGenitiveNames() { }

	public string[] get_MonthNames() { }

	private CalendarId[] get_OptionalCalendars() { }

	public string get_PMDesignator() { }

	public string get_RFC1123Pattern() { }

	public string get_ShortDatePattern() { }

	public string get_ShortTimePattern() { }

	public string get_SortableDateTimePattern() { }

	public string get_TimeSeparator() { }

	private string[] get_UnclonedLongDatePatterns() { }

	private string[] get_UnclonedLongTimePatterns() { }

	private string[] get_UnclonedShortDatePatterns() { }

	private string[] get_UnclonedShortTimePatterns() { }

	private string[] get_UnclonedYearMonthPatterns() { }

	public string get_UniversalSortableDateTimePattern() { }

	public string get_YearMonthPattern() { }

	public string GetAbbreviatedDayName(DayOfWeek dayofweek) { }

	public string GetAbbreviatedEraName(int era) { }

	public string GetAbbreviatedMonthName(int month) { }

	public string[] GetAllDateTimePatterns(char format) { }

	private static string[] GetCombinedPatterns(string[] patterns1, string[] patterns2, string connectString) { }

	public string GetDayName(DayOfWeek dayofweek) { }

	public string GetEraName(int era) { }

	public object GetFormat(Type formatType) { }

	public static DateTimeFormatInfo GetInstance(IFormatProvider provider) { }

	internal static DateTimeFormatInfo GetJapaneseCalendarDTFI() { }

	private static string[] GetMergedPatterns(string[] patterns, string defaultPattern) { }

	public string GetMonthName(int month) { }

	internal static DateTimeFormatInfo GetTaiwanCalendarDTFI() { }

	private DateTimeFormatFlags InitializeFormatFlags() { }

	private void InitializeOverridableProperties(CultureData cultureData, int calendarId) { }

	private void InsertAtCurrentHashNode(TokenHashValue[] hashTable, string str, char ch, TokenType tokenType, int tokenValue, int pos, int hashcode, int hashProbe) { }

	private void InsertHash(TokenHashValue[] hashTable, string str, TokenType tokenType, int tokenValue) { }

	private string[] internalGetAbbreviatedDayOfWeekNames() { }

	private string[] internalGetAbbreviatedDayOfWeekNamesCore() { }

	private string[] internalGetAbbreviatedMonthNames() { }

	private string[] internalGetAbbreviatedMonthNamesCore() { }

	private string[] internalGetDayOfWeekNames() { }

	private string[] internalGetDayOfWeekNamesCore() { }

	private string[] internalGetGenitiveMonthNames(bool abbreviated) { }

	internal string[] internalGetLeapYearMonthNames() { }

	internal string internalGetMonthName(int month, MonthNameStyles style, bool abbreviated) { }

	private string[] internalGetMonthNames() { }

	private string[] internalGetMonthNamesCore() { }

	private bool IsAllowedJapaneseTokenFollowedByNonSpaceLetter(string tokenString, char nextCh) { }

	private static bool IsHebrewChar(char ch) { }

	private static bool IsJapaneseCalendar(Calendar calendar) { }

	private void PopulateSpecialTokenHashTable(TokenHashValue[] temp, ref bool useDateSepAsIgnorableSymbol) { }

	public static DateTimeFormatInfo ReadOnly(DateTimeFormatInfo dtfi) { }

	public void set_Calendar(Calendar value) { }

	internal bool Tokenize(TokenType TokenMask, out TokenType tokenType, out int tokenValue, ref __DTString str) { }

	private static bool TryParseHebrewNumber(ref __DTString str, out bool badFormat, out int number) { }

	internal static void ValidateStyles(DateTimeStyles style, string parameterName) { }

	internal bool YearMonthAdjustment(ref int year, ref int month, bool parsedMonthName) { }

}
