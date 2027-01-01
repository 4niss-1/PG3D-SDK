namespace Mono.Security.X509;

[DefaultMember("Item")]
public class X509CertificateCollection : CollectionBase, IEnumerable
{
	public class X509CertificateEnumerator : IEnumerator
	{
		private IEnumerator enumerator; //Field offset: 0x10

		public X509Certificate Current
		{
			 get { } //Length: 149
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 73
		}

		public X509CertificateEnumerator(X509CertificateCollection mappings) { }

		public X509Certificate get_Current() { }

		public bool MoveNext() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private bool System.Collections.IEnumerator.MoveNext() { }

		private void System.Collections.IEnumerator.Reset() { }

	}


	public X509Certificate Item
	{
		 get { } //Length: 152
	}

	public X509CertificateCollection() { }

	public int Add(X509Certificate value) { }

	public void AddRange(X509CertificateCollection value) { }

	private bool Compare(byte[] array1, byte[] array2) { }

	public bool Contains(X509Certificate value) { }

	public X509Certificate get_Item(int index) { }

	public X509CertificateEnumerator GetEnumerator() { }

	public override int GetHashCode() { }

	public int IndexOf(X509Certificate value) { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}
