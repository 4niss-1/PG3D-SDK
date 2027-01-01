namespace ExitGames.Client.Photon;

public class Protocol16 : IProtocol
{
	public enum GpType
	{
		Unknown = 0,
		Array = 121,
		Boolean = 111,
		Byte = 98,
		ByteArray = 120,
		ObjectArray = 122,
		Short = 107,
		Float = 102,
		Dictionary = 68,
		Double = 100,
		Hashtable = 104,
		Integer = 105,
		IntegerArray = 110,
		Long = 108,
		String = 115,
		StringArray = 97,
		Custom = 99,
		Null = 42,
		EventData = 101,
		OperationRequest = 113,
		OperationResponse = 112,
	}

	private static readonly float[] memFloatBlock; //Field offset: 0x0
	private static readonly byte[] memFloatBlockBytes; //Field offset: 0x8
	private readonly byte[] versionBytes; //Field offset: 0x10
	private readonly byte[] memShort; //Field offset: 0x18
	private readonly long[] memLongBlock; //Field offset: 0x20
	private readonly byte[] memLongBlockBytes; //Field offset: 0x28
	private readonly double[] memDoubleBlock; //Field offset: 0x30
	private readonly byte[] memDoubleBlockBytes; //Field offset: 0x38
	private readonly byte[] memInteger; //Field offset: 0x40
	private readonly byte[] memLong; //Field offset: 0x48
	private readonly byte[] memFloat; //Field offset: 0x50
	private readonly byte[] memDouble; //Field offset: 0x58
	private byte[] memString; //Field offset: 0x60

	internal override string protocolType
	{
		 get { } //Length: 44
	}

	internal override byte[] VersionBytes
	{
		 get { } //Length: 7
	}

	private static Protocol16() { }

	public Protocol16() { }

	private Array CreateArrayByType(byte arrayType, short length) { }

	public override object Deserialize(StreamBuffer din, byte type) { }

	private Array DeserializeArray(StreamBuffer din) { }

	private bool DeserializeBoolean(StreamBuffer din) { }

	public override byte DeserializeByte(StreamBuffer din) { }

	private byte[] DeserializeByteArray(StreamBuffer din) { }

	private object DeserializeCustom(StreamBuffer din, byte customTypeCode) { }

	private IDictionary DeserializeDictionary(StreamBuffer din) { }

	private bool DeserializeDictionaryArray(StreamBuffer din, short size, out Array arrayResult) { }

	private Type DeserializeDictionaryType(StreamBuffer reader, out byte keyTypeCode, out byte valTypeCode) { }

	private double DeserializeDouble(StreamBuffer din) { }

	public override EventData DeserializeEventData(StreamBuffer din) { }

	private float DeserializeFloat(StreamBuffer din) { }

	private Hashtable DeserializeHashTable(StreamBuffer din) { }

	private int[] DeserializeIntArray(StreamBuffer din) { }

	private int DeserializeInteger(StreamBuffer din) { }

	private long DeserializeLong(StreamBuffer din) { }

	private object[] DeserializeObjectArray(StreamBuffer din) { }

	public override OperationRequest DeserializeOperationRequest(StreamBuffer din) { }

	public override OperationResponse DeserializeOperationResponse(StreamBuffer stream) { }

	private Dictionary<byte, object> DeserializeParameterTable(StreamBuffer stream) { }

	public override short DeserializeShort(StreamBuffer din) { }

	private string DeserializeString(StreamBuffer din) { }

	private string[] DeserializeStringArray(StreamBuffer din) { }

	internal override string get_protocolType() { }

	internal override byte[] get_VersionBytes() { }

	private GpType GetCodeOfType(Type type) { }

	private Type GetTypeOfCode(byte typeCode) { }

	public override void Serialize(StreamBuffer dout, object serObject, bool setType) { }

	private void SerializeArray(StreamBuffer dout, Array serObject, bool setType) { }

	private void SerializeBoolean(StreamBuffer dout, bool serObject, bool setType) { }

	private void SerializeByte(StreamBuffer dout, byte serObject, bool setType) { }

	private void SerializeByteArray(StreamBuffer dout, byte[] serObject, bool setType) { }

	private void SerializeByteArraySegment(StreamBuffer dout, byte[] serObject, int offset, int count, bool setType) { }

	private bool SerializeCustom(StreamBuffer dout, object serObject) { }

	private void SerializeDictionary(StreamBuffer dout, IDictionary serObject, bool setType) { }

	private void SerializeDictionaryElements(StreamBuffer writer, object dict, bool setKeyType, bool setValueType) { }

	private void SerializeDictionaryHeader(StreamBuffer writer, Type dictType) { }

	private void SerializeDictionaryHeader(StreamBuffer writer, object dict, out bool setKeyType, out bool setValueType) { }

	private void SerializeDouble(StreamBuffer dout, double serObject, bool setType) { }

	public override void SerializeEventData(StreamBuffer stream, EventData serObject, bool setType) { }

	private void SerializeFloat(StreamBuffer dout, float serObject, bool setType) { }

	private void SerializeHashTable(StreamBuffer dout, Hashtable serObject, bool setType) { }

	private void SerializeIntArrayOptimized(StreamBuffer inWriter, int[] serObject, bool setType) { }

	private void SerializeInteger(StreamBuffer dout, int serObject, bool setType) { }

	private void SerializeLong(StreamBuffer dout, long serObject, bool setType) { }

	private void SerializeObjectArray(StreamBuffer dout, object[] objects, bool setType) { }

	public override void SerializeOperationRequest(StreamBuffer stream, byte operationCode, Dictionary<byte, object> parameters, bool setType) { }

	private void SerializeOperationRequest(StreamBuffer stream, OperationRequest serObject, bool setType) { }

	public override void SerializeOperationResponse(StreamBuffer stream, OperationResponse serObject, bool setType) { }

	private void SerializeParameterTable(StreamBuffer stream, Dictionary<byte, object> parameters) { }

	public override void SerializeShort(StreamBuffer dout, short serObject, bool setType) { }

	public override void SerializeString(StreamBuffer dout, string serObject, bool setType) { }

}
