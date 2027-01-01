namespace System.Text.RegularExpressions;

internal class MatchSparse : Match
{
	internal readonly Hashtable _caps; //Field offset: 0x78

	public override GroupCollection Groups
	{
		 get { } //Length: 151
	}

	internal MatchSparse(Regex regex, Hashtable caps, int capcount, string text, int begpos, int len, int startpos) { }

	public override GroupCollection get_Groups() { }

}
