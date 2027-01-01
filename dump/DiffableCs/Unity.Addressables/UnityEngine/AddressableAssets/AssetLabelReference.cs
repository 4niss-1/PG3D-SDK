namespace UnityEngine.AddressableAssets;

public class AssetLabelReference : IKeyEvaluator
{
	[FormerlySerializedAs("m_labelString")]
	[SerializeField]
	private string m_LabelString; //Field offset: 0x10

	public string labelString
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public object RuntimeKey
	{
		 get { } //Length: 66
	}

	public AssetLabelReference() { }

	public string get_labelString() { }

	public object get_RuntimeKey() { }

	public override int GetHashCode() { }

	public bool RuntimeKeyIsValid() { }

	public void set_labelString(string value) { }

}
