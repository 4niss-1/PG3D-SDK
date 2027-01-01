namespace System.Runtime.Remoting.Messaging;

internal class CallContextRemotingData : ICloneable
{
	private string _logicalCallID; //Field offset: 0x10

	internal bool HasInfo
	{
		 get { } //Length: 9
	}

	internal string LogicalCallID
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public CallContextRemotingData() { }

	public object Clone() { }

	internal bool get_HasInfo() { }

	internal string get_LogicalCallID() { }

	internal void set_LogicalCallID(string value) { }

}
