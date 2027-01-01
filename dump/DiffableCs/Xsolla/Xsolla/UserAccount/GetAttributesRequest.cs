namespace Xsolla.UserAccount;

internal class GetAttributesRequest
{
	public List<string> keys; //Field offset: 0x10
	public int publisher_project_id; //Field offset: 0x18
	public string user_id; //Field offset: 0x20

	public GetAttributesRequest(List<string> attributeKeys, string projectId, string userId) { }

}
