namespace UnityEngine.Localization.SmartFormat.Core.Extensions;

public abstract class FormatterBase : IFormatter, ISerializationCallbackReceiver
{
	[SerializeField]
	private string[] m_Names; //Field offset: 0x10

	public abstract string[] DefaultNames
	{
		 get { } //Length: 0
	}

	public string[] Names
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	protected FormatterBase() { }

	public abstract string[] get_DefaultNames() { }

	public string[] get_Names() { }

	public virtual void OnAfterDeserialize() { }

	public void OnBeforeSerialize() { }

	public void set_Names(string[] value) { }

	public abstract bool TryEvaluateFormat(IFormattingInfo formattingInfo) { }

}
