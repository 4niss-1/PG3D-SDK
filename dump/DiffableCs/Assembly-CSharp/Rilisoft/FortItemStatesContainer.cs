namespace Rilisoft;

internal sealed class FortItemStatesContainer : ISerializationCallbackReceiver
{
	[SerializeField]
	private List<FortItemState> _states; //Field offset: 0x10
	internal Dictionary<string, FortItemState> States; //Field offset: 0x18

	public FortItemStatesContainer() { }

	public void OnAfterDeserialize() { }

	public void OnBeforeSerialize() { }

}
