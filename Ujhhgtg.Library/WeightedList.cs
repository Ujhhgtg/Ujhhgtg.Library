using System.Collections;

namespace Ujhhgtg.Library;

public class WeightedList<T> : IEnumerable<T>
{
    private readonly List<(T Item, double Weight)> _items = [];
    private readonly Random _random = new();

    public void Add(T item, double weight)
    {
        if (weight < 0)
            throw new ArgumentException("weight cannot be negative", nameof(weight));

        _items.Add((item, weight));
    }

    public void Remove(T item, double? weight = null)
    {
        if (weight is null)
        {
            _items.RemoveAll(pair => Equals(pair.Item, item));
        }
        else
        {
            // ReSharper disable once CompareOfFloatsByEqualityOperator
            _items.RemoveAll(pair => Equals(pair.Item, item) && pair.Weight == weight);
        }
    }

    public IEnumerator<T> GetEnumerator()
    {
        var totalWeight = _items.Sum(i => i.Weight);

        var cumulativeWeight = 0d;
        foreach (var (item, weight) in _items)
        {
            cumulativeWeight += weight;
            if (_random.NextDouble() < cumulativeWeight / totalWeight)
            {
                yield return item;
                yield break;
            }
        }
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
