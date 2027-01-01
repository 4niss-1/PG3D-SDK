namespace System.Net.Security;

public class SslStream : AuthenticatedStream
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass21_0
	{
		public LocalCertificateSelectionCallback callback; //Field offset: 0x10
		public SslStream <>4__this; //Field offset: 0x18

		public <>c__DisplayClass21_0() { }

		internal X509Certificate <SetAndVerifySelectionCallback>b__0(string t, X509CertificateCollection lc, X509Certificate rc, string[] ai) { }

	}

	private MobileTlsProvider provider; //Field offset: 0x38
	private MonoTlsSettings settings; //Field offset: 0x40
	private RemoteCertificateValidationCallback validationCallback; //Field offset: 0x48
	private LocalCertificateSelectionCallback selectionCallback; //Field offset: 0x50
	private MobileAuthenticatedStream impl; //Field offset: 0x58
	private bool explicitSettings; //Field offset: 0x60

	public override bool CanRead
	{
		 get { } //Length: 34
	}

	public override bool CanSeek
	{
		 get { } //Length: 3
	}

	public override bool CanTimeout
	{
		 get { } //Length: 42
	}

	public override bool CanWrite
	{
		 get { } //Length: 34
	}

	internal MobileAuthenticatedStream Impl
	{
		 get { } //Length: 102
	}

	internal string InternalTargetHost
	{
		 get { } //Length: 109
	}

	public override bool IsAuthenticated
	{
		 get { } //Length: 121
	}

	public override long Length
	{
		 get { } //Length: 121
	}

	public virtual X509Certificate LocalCertificate
	{
		 get { } //Length: 108
	}

	public override long Position
	{
		 get { } //Length: 121
		 set { } //Length: 95
	}

	public override int ReadTimeout
	{
		 get { } //Length: 121
		 set { } //Length: 121
	}

	public override int WriteTimeout
	{
		 get { } //Length: 121
		 set { } //Length: 121
	}

	public SslStream(Stream innerStream) { }

	public SslStream(Stream innerStream, bool leaveInnerStreamOpen) { }

	public SslStream(Stream innerStream, bool leaveInnerStreamOpen, RemoteCertificateValidationCallback userCertificateValidationCallback) { }

	public SslStream(Stream innerStream, bool leaveInnerStreamOpen, RemoteCertificateValidationCallback userCertificateValidationCallback, LocalCertificateSelectionCallback userCertificateSelectionCallback) { }

	internal SslStream(Stream innerStream, bool leaveInnerStreamOpen, MonoTlsProvider provider, MonoTlsSettings settings) { }

	public virtual void AuthenticateAsClient(string targetHost) { }

	public virtual void AuthenticateAsClient(string targetHost, X509CertificateCollection clientCertificates, SslProtocols enabledSslProtocols, bool checkCertificateRevocation) { }

	public virtual Task AuthenticateAsClientAsync(string targetHost, X509CertificateCollection clientCertificates, SslProtocols enabledSslProtocols, bool checkCertificateRevocation) { }

	public virtual void AuthenticateAsServer(X509Certificate serverCertificate, bool clientCertificateRequired, SslProtocols enabledSslProtocols, bool checkCertificateRevocation) { }

	public virtual IAsyncResult BeginAuthenticateAsClient(string targetHost, X509CertificateCollection clientCertificates, SslProtocols enabledSslProtocols, bool checkCertificateRevocation, AsyncCallback asyncCallback, object asyncState) { }

	public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback callback, object state) { }

	public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state) { }

	private void CheckDisposed() { }

	protected override void Dispose(bool disposing) { }

	public virtual void EndAuthenticateAsClient(IAsyncResult asyncResult) { }

	public override int EndRead(IAsyncResult asyncResult) { }

	public override void EndWrite(IAsyncResult asyncResult) { }

	public override void Flush() { }

	public override Task FlushAsync(CancellationToken cancellationToken) { }

	public override bool get_CanRead() { }

	public override bool get_CanSeek() { }

	public override bool get_CanTimeout() { }

	public override bool get_CanWrite() { }

	internal MobileAuthenticatedStream get_Impl() { }

	internal string get_InternalTargetHost() { }

	public override bool get_IsAuthenticated() { }

	public override long get_Length() { }

	public virtual X509Certificate get_LocalCertificate() { }

	public override long get_Position() { }

	public override int get_ReadTimeout() { }

	public override int get_WriteTimeout() { }

	private static MobileTlsProvider GetProvider() { }

	public override int Read(byte[] buffer, int offset, int count) { }

	public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

	public override long Seek(long offset, SeekOrigin origin) { }

	public override void set_Position(long value) { }

	public override void set_ReadTimeout(int value) { }

	public override void set_WriteTimeout(int value) { }

	private void SetAndVerifySelectionCallback(LocalCertificateSelectionCallback callback) { }

	private void SetAndVerifyValidationCallback(RemoteCertificateValidationCallback callback) { }

	public override void SetLength(long value) { }

	public override void Write(byte[] buffer, int offset, int count) { }

	public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

}
