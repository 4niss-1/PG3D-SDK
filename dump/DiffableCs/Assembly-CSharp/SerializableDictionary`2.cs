//Type is in global namespace

public abstract class SerializableDictionary`2 : ISerializationCallbackReceiver
{
	[SerializeField]
	private K[] keys; //Field offset: 0x0
	[SerializeField]
	private V[] values; //Field offset: 0x0
	public Dictionary<K, V> dictionary; //Field offset: 0x0

	protected SerializableDictionary`2() { }

	public void OnAfterDeserialize() { }

	public void OnBeforeSerialize() { }

	public static T 世世世丛世丂丕丏丏() { }

}
