namespace System.Globalization;

public class UmAlQuraCalendar : Calendar
{
	internal struct DateMapping
	{
		internal int HijriMonthsLengthFlags; //Field offset: 0x0
		internal DateTime GregorianDate; //Field offset: 0x8

		internal DateMapping(int MonthsLengthFlags, int GYear, int GMonth, int GDay) { }

	}

	private static readonly DateMapping[] HijriYearInfo; //Field offset: 0x0
	internal static DateTime minDate; //Field offset: 0x8
	internal static DateTime maxDate; //Field offset: 0x10

	internal override int BaseCalendarID
	{
		 get { } //Length: 6
	}

	public override int[] Eras
	{
		 get { } //Length: 83
	}

	internal override int ID
	{
		 get { } //Length: 6
	}

	public override DateTime MaxSupportedDateTime
	{
		 get { } //Length: 79
	}

	public override DateTime MinSupportedDateTime
	{
		 get { } //Length: 79
	}

	public override int TwoDigitYearMax
	{
		 get { } //Length: 108
		 set { } //Length: 276
	}

	private static UmAlQuraCalendar() { }

	public UmAlQuraCalendar() { }

	internal static void CheckEraRange(int era) { }

	internal static void CheckTicksRange(long ticks) { }

	internal static void CheckYearMonthRange(int year, int month, int era) { }

	internal static void CheckYearRange(int year, int era) { }

	private static void ConvertGregorianToHijri(DateTime time, ref int HijriYear, ref int HijriMonth, ref int HijriDay) { }

	private static void ConvertHijriToGregorian(int HijriYear, int HijriMonth, int HijriDay, ref int yg, ref int mg, ref int dg) { }

	internal override int get_BaseCalendarID() { }

	public override int[] get_Eras() { }

	internal override int get_ID() { }

	public override DateTime get_MaxSupportedDateTime() { }

	public override DateTime get_MinSupportedDateTime() { }

	public override int get_TwoDigitYearMax() { }

	private static long GetAbsoluteDateUmAlQura(int year, int month, int day) { }

	internal virtual int GetDatePart(DateTime time, int part) { }

	public override int GetDayOfMonth(DateTime time) { }

	public override DayOfWeek GetDayOfWeek(DateTime time) { }

	public override int GetDaysInMonth(int year, int month, int era) { }

	public override int GetDaysInYear(int year, int era) { }

	public override int GetEra(DateTime time) { }

	public override int GetMonth(DateTime time) { }

	public override int GetMonthsInYear(int year, int era) { }

	public override int GetYear(DateTime time) { }

	private static DateMapping[] InitDateMapping() { }

	public override bool IsLeapYear(int year, int era) { }

	internal static int RealGetDaysInYear(int year) { }

	public override void set_TwoDigitYearMax(int value) { }

	public override DateTime ToDateTime(int year, int month, int day, int hour, int minute, int second, int millisecond, int era) { }

	public override int ToFourDigitYear(int year) { }

}
