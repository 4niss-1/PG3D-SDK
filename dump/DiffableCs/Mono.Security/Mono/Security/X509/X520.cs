namespace Mono.Security.X509;

public class X520
{
	public abstract class AttributeTypeAndValue
	{
		private string oid; //Field offset: 0x10
		private string attrValue; //Field offset: 0x18
		private int upperBound; //Field offset: 0x20
		private byte encoding; //Field offset: 0x24

		public string Value
		{
			 set { } //Length: 183
		}

		protected AttributeTypeAndValue(string oid, int upperBound) { }

		protected AttributeTypeAndValue(string oid, int upperBound, byte encoding) { }

		internal ASN1 GetASN1(byte encoding) { }

		internal ASN1 GetASN1() { }

		private byte SelectBestEncoding() { }

		public void set_Value(string value) { }

	}

	public class CommonName : AttributeTypeAndValue
	{

		public CommonName() { }

	}

	public class CountryName : AttributeTypeAndValue
	{

		public CountryName() { }

	}

	public class DnQualifier : AttributeTypeAndValue
	{

		public DnQualifier() { }

	}

	public class DomainComponent : AttributeTypeAndValue
	{

		public DomainComponent() { }

	}

	public class EmailAddress : AttributeTypeAndValue
	{

		public EmailAddress() { }

	}

	public class GivenName : AttributeTypeAndValue
	{

		public GivenName() { }

	}

	public class Initial : AttributeTypeAndValue
	{

		public Initial() { }

	}

	public class LocalityName : AttributeTypeAndValue
	{

		public LocalityName() { }

	}

	public class Oid : AttributeTypeAndValue
	{

		public Oid(string oid) { }

	}

	public class OrganizationalUnitName : AttributeTypeAndValue
	{

		public OrganizationalUnitName() { }

	}

	public class OrganizationName : AttributeTypeAndValue
	{

		public OrganizationName() { }

	}

	public class SerialNumber : AttributeTypeAndValue
	{

		public SerialNumber() { }

	}

	public class StateOrProvinceName : AttributeTypeAndValue
	{

		public StateOrProvinceName() { }

	}

	public class Surname : AttributeTypeAndValue
	{

		public Surname() { }

	}

	public class Title : AttributeTypeAndValue
	{

		public Title() { }

	}

	public class UserId : AttributeTypeAndValue
	{

		public UserId() { }

	}


}
