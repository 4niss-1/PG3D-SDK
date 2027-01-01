namespace UnityEngine.InputSystem.HID;

internal static class HIDParser
{
	private struct HIDItemStateGlobal
	{
		public Nullable<int> usagePage; //Field offset: 0x0
		public Nullable<int> logicalMinimum; //Field offset: 0x8
		public Nullable<int> logicalMaximum; //Field offset: 0x10
		public Nullable<int> physicalMinimum; //Field offset: 0x18
		public Nullable<int> physicalMaximum; //Field offset: 0x20
		public Nullable<int> unitExponent; //Field offset: 0x28
		public Nullable<int> unit; //Field offset: 0x30
		public Nullable<int> reportSize; //Field offset: 0x38
		public Nullable<int> reportCount; //Field offset: 0x40
		public Nullable<int> reportId; //Field offset: 0x48

		public int GetPhysicalMax() { }

		public int GetPhysicalMin() { }

		public UsagePage GetUsagePage(int index, ref HIDItemStateLocal localItemState) { }

	}

	private struct HIDItemStateLocal
	{
		public Nullable<int> usage; //Field offset: 0x0
		public Nullable<int> usageMinimum; //Field offset: 0x8
		public Nullable<int> usageMaximum; //Field offset: 0x10
		public Nullable<int> designatorIndex; //Field offset: 0x18
		public Nullable<int> designatorMinimum; //Field offset: 0x20
		public Nullable<int> designatorMaximum; //Field offset: 0x28
		public Nullable<int> stringIndex; //Field offset: 0x30
		public Nullable<int> stringMinimum; //Field offset: 0x38
		public Nullable<int> stringMaximum; //Field offset: 0x40
		public List<int> usageList; //Field offset: 0x48

		public int GetUsage(int index) { }

		public static void Reset(ref HIDItemStateLocal state) { }

		public void SetUsage(int value) { }

	}

	private enum HIDItemTypeAndTag
	{
		Input = 128,
		Output = 144,
		Feature = 176,
		Collection = 160,
		EndCollection = 192,
		UsagePage = 4,
		LogicalMinimum = 20,
		LogicalMaximum = 36,
		PhysicalMinimum = 52,
		PhysicalMaximum = 68,
		UnitExponent = 84,
		Unit = 100,
		ReportSize = 116,
		ReportID = 132,
		ReportCount = 148,
		Push = 164,
		Pop = 180,
		Usage = 8,
		UsageMinimum = 24,
		UsageMaximum = 40,
		DesignatorIndex = 56,
		DesignatorMinimum = 72,
		DesignatorMaximum = 88,
		StringIndex = 120,
		StringMinimum = 136,
		StringMaximum = 152,
		Delimiter = 168,
	}

	private struct HIDReportData
	{
		public int reportId; //Field offset: 0x0
		public HIDReportType reportType; //Field offset: 0x4
		public int currentBitOffset; //Field offset: 0x8

		public static int FindOrAddReport(Nullable<int> reportId, HIDReportType reportType, List<HIDReportData> reports) { }

	}


	public static bool ParseReportDescriptor(byte[] buffer, ref HIDDeviceDescriptor deviceDescriptor) { }

	public static bool ParseReportDescriptor(byte* bufferPtr, int bufferLength, ref HIDDeviceDescriptor deviceDescriptor) { }

	private static int ReadData(int itemSize, byte* currentPtr, byte* endPtr) { }

}
