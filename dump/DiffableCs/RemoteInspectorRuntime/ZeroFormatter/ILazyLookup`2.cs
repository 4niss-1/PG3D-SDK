namespace ZeroFormatter;

internal interface ILazyLookup`2 : ILookup<TKey, TElement>, IEnumerable<IGrouping<TKey, TElement>>, IEnumerable
{

}
