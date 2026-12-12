using Godot;

namespace GodotUtilities;

public static class CollectionExtension
{
    extension<T>(ICollection<T> collection)
    {
        /// <summary>
        /// Determines whether the specified collection contains no elements.
        /// </summary>
        public bool IsEmpty()
        {
            ArgumentNullException.ThrowIfNull(collection);
            return collection.Count == 0;
        }
    }

    extension<T>(List<T> list)
    {
        /// <summary>
        /// Adds the specified item to the list if it is not already present.
        /// </summary>
        public bool AddUnique(T item)
        {
            ArgumentNullException.ThrowIfNull(list);
    
            if (list.Contains(item))
                return false;
    
            list.Add(item);
            return true;
        }
    }

    extension<T>(IList<T> list)
    {
        public T PickRandom(RandomNumberGenerator rng = null)
        {
            ArgumentNullException.ThrowIfNull(list);
    
            if (list.IsEmpty())
                throw new InvalidOperationException("Cannot pick from an empty list.");
    
            var random = rng ?? MathUtil.RNG;
            var index = random.RandiRange(0, list.Count - 1);
    
            return list[index];
        }
    
        public void Shuffle(RandomNumberGenerator rng = null)
        {
            ArgumentNullException.ThrowIfNull(list);
    
            var random = rng ?? MathUtil.RNG;
    
            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = random.RandiRange(0, i);
                (list[i], list[j]) = (list[j], list[i]);
            }
        }   
    }
}
