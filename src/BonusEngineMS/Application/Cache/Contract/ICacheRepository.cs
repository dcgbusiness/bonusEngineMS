namespace BonusEngineMS.Application.Cache.Contract;

public interface ICacheRepository
{
    /// <summary>
    /// Adds a new key-value pair to the cache.
    /// </summary>
    /// <param name="key">The key of the item to be added.</param>
    /// <param name="value">The value of the item to be added.</param>
    /// <param name="expiryTime">The optional expiry time for the item. If provided, the item will automatically expire after the specified time.</param>
    /// <returns>
    /// A boolean value indicating whether the item was added successfully or not.
    /// </returns>
    public Task<bool> Add(string key, string value, TimeSpan? expiryTime);

    /// <summary>
    /// Checks if a key is present in the cache.
    /// </summary>
    /// <param name="key">The key to check for.</param>
    /// <returns>
    /// A boolean value indicating whether the key is present in the cache or not.
    /// </returns>
    public Task<bool> IsPresent(string key);

    /// <summary>
    /// Clears the cache item with the specified key.
    /// </summary>
    /// <param name="key">The key of the cache item to clear.</param>
    /// <returns>
    /// A boolean value indicating whether the cache item was cleared successfully or not.
    /// </returns>
    public Task<bool> Clear(string key);

    /// <summary>
    /// Retrieves the value associated with the given key.
    /// </summary>
    /// <param name="key">The key to look up in the cache.</param>
    /// <returns>The value associated with the key, or null if the key does not exist.</returns>
    public Task<string?> Get(string key);
}
