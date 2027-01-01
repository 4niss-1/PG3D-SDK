namespace UnityEngine.Purchasing;

public class Price : ISerializationCallbackReceiver
{
	public decimal value; //Field offset: 0x10
	[SerializeField]
	private int[] data; //Field offset: 0x20
	[SerializeField]
	private double num; //Field offset: 0x28

	public Price() { }

	public void OnAfterDeserialize() { }

	public void OnBeforeSerialize() { }

}
