namespace Org.BouncyCastle.Asn1;

public class DerUtcTime : Asn1Object
{
	private readonly string time; //Field offset: 0x10

	[Obsolete("Use 'AdjustedTimeString' property instead")]
	public string AdjustedTime
	{
		 get { } //Length: 7
	}

	public string AdjustedTimeString
	{
		 get { } //Length: 120
	}

	public string TimeString
	{
		 get { } //Length: 830
	}

	public DerUtcTime(string time) { }

	public DerUtcTime(DateTime time) { }

	internal DerUtcTime(byte[] bytes) { }

	protected override bool Asn1Equals(Asn1Object asn1Object) { }

	protected override int Asn1GetHashCode() { }

	internal override void Encode(DerOutputStream derOut) { }

	public string get_AdjustedTime() { }

	public string get_AdjustedTimeString() { }

	public string get_TimeString() { }

	public static DerUtcTime GetInstance(object obj) { }

	public static DerUtcTime GetInstance(Asn1TaggedObject obj, bool isExplicit) { }

	private byte[] GetOctets() { }

	private DateTime ParseDateString(string dateStr, string formatStr) { }

	public DateTime ToAdjustedDateTime() { }

	public DateTime ToDateTime() { }

	public override string ToString() { }

}
