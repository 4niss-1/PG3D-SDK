namespace Sentry.Unity.Native;

[Nullable(0)]
[NullableContext(1)]
public class NativeScopeObserver : ScopeObserver
{

	public NativeScopeObserver(SentryOptions options) { }

	public override void AddBreadcrumbImpl(Breadcrumb breadcrumb) { }

	public override void AddByteAttachmentImpl(byte[] data, string fileName, string contentType) { }

	public override void AddFileAttachmentImpl(string filePath, string fileName, string contentType) { }

	public override void ClearAttachmentsImpl() { }

	private static string GetTimestamp(DateTimeOffset timestamp) { }

	public override void SetExtraImpl(string key, string value) { }

	public override void SetTagImpl(string key, string value) { }

	public override void SetTraceImpl(SentryId traceId, SpanId spanId) { }

	public override void SetUserImpl(SentryUser user) { }

	public override void UnsetTagImpl(string key) { }

	public override void UnsetUserImpl() { }

}
