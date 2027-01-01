namespace UnityEngine.Localization.SmartFormat.Core.Extensions;

public interface IFormatter
{

	public string[] Names
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public string[] get_Names() { }

	public void set_Names(string[] value) { }

	public bool TryEvaluateFormat(IFormattingInfo formattingInfo) { }

}
