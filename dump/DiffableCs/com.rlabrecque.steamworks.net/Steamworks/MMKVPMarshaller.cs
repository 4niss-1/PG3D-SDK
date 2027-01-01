namespace Steamworks;

public class MMKVPMarshaller
{
	private nint m_pNativeArray; //Field offset: 0x10
	private nint m_pArrayEntries; //Field offset: 0x18

	public MMKVPMarshaller(MatchMakingKeyValuePair_t[] filters) { }

	protected override void Finalize() { }

	public static nint op_Implicit(MMKVPMarshaller that) { }

}
