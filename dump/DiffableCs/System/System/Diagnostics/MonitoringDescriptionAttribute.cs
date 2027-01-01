namespace System.Diagnostics;

[AttributeUsage(AttributeTargets::All (32767))]
public class MonitoringDescriptionAttribute : DescriptionAttribute
{

	public override string Description
	{
		 get { } //Length: 5
	}

	public MonitoringDescriptionAttribute(string description) { }

	public override string get_Description() { }

}
