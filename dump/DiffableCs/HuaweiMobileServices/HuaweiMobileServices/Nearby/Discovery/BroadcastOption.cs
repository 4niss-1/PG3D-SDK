namespace HuaweiMobileServices.Nearby.Discovery;

public class BroadcastOption : JavaObjectWrapper
{
	public class Builder : JavaObjectWrapper
	{

		public Builder(AndroidJavaObject javaObject) { }

		public Builder() { }

		public BroadcastOption Build() { }

		public Builder SetPolicy(Policy policy) { }

	}


	public Policy Policy
	{
		 get { } //Length: 103
	}

	public BroadcastOption(AndroidJavaObject javaObject) { }

	public Policy get_Policy() { }

}
