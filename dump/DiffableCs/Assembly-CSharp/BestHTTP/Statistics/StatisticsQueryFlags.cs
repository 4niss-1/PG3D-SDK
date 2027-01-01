namespace BestHTTP.Statistics;

[Flags]
public enum StatisticsQueryFlags
{
	Connections = 1,
	Cache = 2,
	Cookies = 4,
	All = 255,
}
