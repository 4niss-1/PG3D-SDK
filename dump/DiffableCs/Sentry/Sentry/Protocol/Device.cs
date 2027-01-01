namespace Sentry.Protocol;

[Nullable(0)]
[NullableContext(2)]
public sealed class Device : ISentryJsonSerializable, ICloneable<Device>, IUpdatable<Device>, IUpdatable
{
	[CompilerGenerated]
	private TimeZoneInfo <Timezone>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private string <Name>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private string <Manufacturer>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private string <Brand>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private string <Family>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private string <Model>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private string <ModelId>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private string <Architecture>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private Nullable<float> <BatteryLevel>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private Nullable<bool> <IsCharging>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private Nullable<bool> <IsOnline>k__BackingField; //Field offset: 0x5A
	[CompilerGenerated]
	private Nullable<DeviceOrientation> <Orientation>k__BackingField; //Field offset: 0x5C
	[CompilerGenerated]
	private Nullable<bool> <Simulator>k__BackingField; //Field offset: 0x64
	[CompilerGenerated]
	private Nullable<long> <MemorySize>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private Nullable<long> <FreeMemory>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private Nullable<long> <UsableMemory>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private Nullable<bool> <LowMemory>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private Nullable<long> <StorageSize>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private Nullable<long> <FreeStorage>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private Nullable<long> <ExternalStorageSize>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	private Nullable<long> <ExternalFreeStorage>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	private string <ScreenResolution>k__BackingField; //Field offset: 0xE0
	[CompilerGenerated]
	private Nullable<float> <ScreenDensity>k__BackingField; //Field offset: 0xE8
	[CompilerGenerated]
	private Nullable<int> <ScreenDpi>k__BackingField; //Field offset: 0xF0
	[CompilerGenerated]
	private Nullable<DateTimeOffset> <BootTime>k__BackingField; //Field offset: 0xF8
	[CompilerGenerated]
	private Nullable<int> <ProcessorCount>k__BackingField; //Field offset: 0x110
	[CompilerGenerated]
	private string <CpuDescription>k__BackingField; //Field offset: 0x118
	[CompilerGenerated]
	private Nullable<float> <ProcessorFrequency>k__BackingField; //Field offset: 0x120
	[CompilerGenerated]
	private string <DeviceType>k__BackingField; //Field offset: 0x128
	[CompilerGenerated]
	private string <BatteryStatus>k__BackingField; //Field offset: 0x130
	[CompilerGenerated]
	private string <DeviceUniqueIdentifier>k__BackingField; //Field offset: 0x138
	[CompilerGenerated]
	private Nullable<bool> <SupportsVibration>k__BackingField; //Field offset: 0x140
	[CompilerGenerated]
	private Nullable<bool> <SupportsAccelerometer>k__BackingField; //Field offset: 0x142
	[CompilerGenerated]
	private Nullable<bool> <SupportsGyroscope>k__BackingField; //Field offset: 0x144
	[CompilerGenerated]
	private Nullable<bool> <SupportsAudio>k__BackingField; //Field offset: 0x146
	[CompilerGenerated]
	private Nullable<bool> <SupportsLocationService>k__BackingField; //Field offset: 0x148

	public string Architecture
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Nullable<float> BatteryLevel
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public string BatteryStatus
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public Nullable<DateTimeOffset> BootTime
	{
		[CompilerGenerated]
		 get { } //Length: 27
		[CompilerGenerated]
		 set { } //Length: 24
	}

	public string Brand
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public string CpuDescription
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public string DeviceType
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public string DeviceUniqueIdentifier
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public Nullable<long> ExternalFreeStorage
	{
		[CompilerGenerated]
		 get { } //Length: 14
		[CompilerGenerated]
		 set { } //Length: 11
	}

	public Nullable<long> ExternalStorageSize
	{
		[CompilerGenerated]
		 get { } //Length: 14
		[CompilerGenerated]
		 set { } //Length: 11
	}

	public string Family
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Nullable<long> FreeMemory
	{
		[CompilerGenerated]
		 get { } //Length: 11
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Nullable<long> FreeStorage
	{
		[CompilerGenerated]
		 get { } //Length: 14
		[CompilerGenerated]
		 set { } //Length: 11
	}

	public Nullable<bool> IsCharging
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public Nullable<bool> IsOnline
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public Nullable<bool> LowMemory
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public string Manufacturer
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Nullable<long> MemorySize
	{
		[CompilerGenerated]
		 get { } //Length: 11
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public string Model
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public string ModelId
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public string Name
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Nullable<DeviceOrientation> Orientation
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public Nullable<int> ProcessorCount
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Nullable<float> ProcessorFrequency
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Nullable<float> ScreenDensity
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Nullable<int> ScreenDpi
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public string ScreenResolution
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public Nullable<bool> Simulator
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public Nullable<long> StorageSize
	{
		[CompilerGenerated]
		 get { } //Length: 14
		[CompilerGenerated]
		 set { } //Length: 11
	}

	public Nullable<bool> SupportsAccelerometer
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Nullable<bool> SupportsAudio
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Nullable<bool> SupportsGyroscope
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Nullable<bool> SupportsLocationService
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Nullable<bool> SupportsVibration
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public TimeZoneInfo Timezone
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Nullable<long> UsableMemory
	{
		[CompilerGenerated]
		 get { } //Length: 14
		[CompilerGenerated]
		 set { } //Length: 11
	}

	public Device() { }

	[NullableContext(1)]
	public static Device FromJson(JsonElement json) { }

	[CompilerGenerated]
	public string get_Architecture() { }

	[CompilerGenerated]
	public Nullable<float> get_BatteryLevel() { }

	[CompilerGenerated]
	public string get_BatteryStatus() { }

	[CompilerGenerated]
	public Nullable<DateTimeOffset> get_BootTime() { }

	[CompilerGenerated]
	public string get_Brand() { }

	[CompilerGenerated]
	public string get_CpuDescription() { }

	[CompilerGenerated]
	public string get_DeviceType() { }

	[CompilerGenerated]
	public string get_DeviceUniqueIdentifier() { }

	[CompilerGenerated]
	public Nullable<long> get_ExternalFreeStorage() { }

	[CompilerGenerated]
	public Nullable<long> get_ExternalStorageSize() { }

	[CompilerGenerated]
	public string get_Family() { }

	[CompilerGenerated]
	public Nullable<long> get_FreeMemory() { }

	[CompilerGenerated]
	public Nullable<long> get_FreeStorage() { }

	[CompilerGenerated]
	public Nullable<bool> get_IsCharging() { }

	[CompilerGenerated]
	public Nullable<bool> get_IsOnline() { }

	[CompilerGenerated]
	public Nullable<bool> get_LowMemory() { }

	[CompilerGenerated]
	public string get_Manufacturer() { }

	[CompilerGenerated]
	public Nullable<long> get_MemorySize() { }

	[CompilerGenerated]
	public string get_Model() { }

	[CompilerGenerated]
	public string get_ModelId() { }

	[CompilerGenerated]
	public string get_Name() { }

	[CompilerGenerated]
	public Nullable<DeviceOrientation> get_Orientation() { }

	[CompilerGenerated]
	public Nullable<int> get_ProcessorCount() { }

	[CompilerGenerated]
	public Nullable<float> get_ProcessorFrequency() { }

	[CompilerGenerated]
	public Nullable<float> get_ScreenDensity() { }

	[CompilerGenerated]
	public Nullable<int> get_ScreenDpi() { }

	[CompilerGenerated]
	public string get_ScreenResolution() { }

	[CompilerGenerated]
	public Nullable<bool> get_Simulator() { }

	[CompilerGenerated]
	public Nullable<long> get_StorageSize() { }

	[CompilerGenerated]
	public Nullable<bool> get_SupportsAccelerometer() { }

	[CompilerGenerated]
	public Nullable<bool> get_SupportsAudio() { }

	[CompilerGenerated]
	public Nullable<bool> get_SupportsGyroscope() { }

	[CompilerGenerated]
	public Nullable<bool> get_SupportsLocationService() { }

	[CompilerGenerated]
	public Nullable<bool> get_SupportsVibration() { }

	[CompilerGenerated]
	public TimeZoneInfo get_Timezone() { }

	[CompilerGenerated]
	public Nullable<long> get_UsableMemory() { }

	[NullableContext(1)]
	private Device Sentry.Internal.ICloneable<Sentry.Protocol.Device>.Clone() { }

	[NullableContext(1)]
	private void Sentry.Internal.IUpdatable.UpdateFrom(object source) { }

	[NullableContext(1)]
	private void Sentry.Internal.IUpdatable<Sentry.Protocol.Device>.UpdateFrom(Device source) { }

	[CompilerGenerated]
	public void set_Architecture(string value) { }

	[CompilerGenerated]
	public void set_BatteryLevel(Nullable<float> value) { }

	[CompilerGenerated]
	public void set_BatteryStatus(string value) { }

	[CompilerGenerated]
	public void set_BootTime(Nullable<DateTimeOffset> value) { }

	[CompilerGenerated]
	public void set_Brand(string value) { }

	[CompilerGenerated]
	public void set_CpuDescription(string value) { }

	[CompilerGenerated]
	public void set_DeviceType(string value) { }

	[CompilerGenerated]
	public void set_DeviceUniqueIdentifier(string value) { }

	[CompilerGenerated]
	public void set_ExternalFreeStorage(Nullable<long> value) { }

	[CompilerGenerated]
	public void set_ExternalStorageSize(Nullable<long> value) { }

	[CompilerGenerated]
	public void set_Family(string value) { }

	[CompilerGenerated]
	public void set_FreeMemory(Nullable<long> value) { }

	[CompilerGenerated]
	public void set_FreeStorage(Nullable<long> value) { }

	[CompilerGenerated]
	public void set_IsCharging(Nullable<bool> value) { }

	[CompilerGenerated]
	public void set_IsOnline(Nullable<bool> value) { }

	[CompilerGenerated]
	public void set_LowMemory(Nullable<bool> value) { }

	[CompilerGenerated]
	public void set_Manufacturer(string value) { }

	[CompilerGenerated]
	public void set_MemorySize(Nullable<long> value) { }

	[CompilerGenerated]
	public void set_Model(string value) { }

	[CompilerGenerated]
	public void set_ModelId(string value) { }

	[CompilerGenerated]
	public void set_Name(string value) { }

	[CompilerGenerated]
	public void set_Orientation(Nullable<DeviceOrientation> value) { }

	[CompilerGenerated]
	public void set_ProcessorCount(Nullable<int> value) { }

	[CompilerGenerated]
	public void set_ProcessorFrequency(Nullable<float> value) { }

	[CompilerGenerated]
	public void set_ScreenDensity(Nullable<float> value) { }

	[CompilerGenerated]
	public void set_ScreenDpi(Nullable<int> value) { }

	[CompilerGenerated]
	public void set_ScreenResolution(string value) { }

	[CompilerGenerated]
	public void set_Simulator(Nullable<bool> value) { }

	[CompilerGenerated]
	public void set_StorageSize(Nullable<long> value) { }

	[CompilerGenerated]
	public void set_SupportsAccelerometer(Nullable<bool> value) { }

	[CompilerGenerated]
	public void set_SupportsAudio(Nullable<bool> value) { }

	[CompilerGenerated]
	public void set_SupportsGyroscope(Nullable<bool> value) { }

	[CompilerGenerated]
	public void set_SupportsLocationService(Nullable<bool> value) { }

	[CompilerGenerated]
	public void set_SupportsVibration(Nullable<bool> value) { }

	[CompilerGenerated]
	public void set_Timezone(TimeZoneInfo value) { }

	[CompilerGenerated]
	public void set_UsableMemory(Nullable<long> value) { }

	private static TimeZoneInfo TryParseTimezone(JsonElement json) { }

	[NullableContext(1)]
	public void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger _) { }

}
