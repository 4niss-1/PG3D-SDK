namespace System.Net.NetworkInformation;

public abstract class NetworkInterface
{

	public virtual NetworkInterfaceType NetworkInterfaceType
	{
		 get { } //Length: 62
	}

	public virtual OperationalStatus OperationalStatus
	{
		 get { } //Length: 62
	}

	protected NetworkInterface() { }

	public virtual NetworkInterfaceType get_NetworkInterfaceType() { }

	public virtual OperationalStatus get_OperationalStatus() { }

	public static NetworkInterface[] GetAllNetworkInterfaces() { }

	public virtual PhysicalAddress GetPhysicalAddress() { }

}
