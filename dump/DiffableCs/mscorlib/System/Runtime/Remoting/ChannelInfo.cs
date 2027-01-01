namespace System.Runtime.Remoting;

internal class ChannelInfo : IChannelInfo
{
	private object[] channelData; //Field offset: 0x10

	public object[] ChannelData
	{
		 get { } //Length: 5
	}

	public ChannelInfo() { }

	public ChannelInfo(object remoteChannelData) { }

	public object[] get_ChannelData() { }

}
