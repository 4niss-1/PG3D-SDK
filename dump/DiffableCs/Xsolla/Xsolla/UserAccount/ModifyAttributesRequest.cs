namespace Xsolla.UserAccount;

internal class ModifyAttributesRequest
{
	public List<UserAttribute> attributes; //Field offset: 0x10
	public int publisher_project_id; //Field offset: 0x18
	public List<string> removing_keys; //Field offset: 0x20

	public ModifyAttributesRequest(List<UserAttribute> attributes, string projectId, List<string> removingKeys) { }

}
