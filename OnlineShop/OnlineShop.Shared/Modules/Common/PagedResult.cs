namespace OnlineShop.Shared.Modules.Common
{
    public class PagedResult<T>
    {
        /// <summary>
        /// Represents a paged result with items and total count.
        /// </summary>
        /// <typeparam name="T">Type of the items</typeparam>
      
            public IEnumerable<T> Items { get; set; } = Enumerable.Empty<T>();
            public int Total { get; set; }
        }
    }