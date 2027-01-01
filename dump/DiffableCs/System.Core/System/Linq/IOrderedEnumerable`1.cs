namespace System.Linq;

public interface IOrderedEnumerable`1 : IEnumerable<TElement>, IEnumerable
{

	public IOrderedEnumerable<TElement> CreateOrderedEnumerable(Func<TElement, TKey> keySelector, IComparer<TKey> comparer, bool descending) { }

}
