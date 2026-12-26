using StackExchange.Redis;

namespace DistributedRateLimiting.Api;

public class RedisFixedWindow(IConnectionMultiplexer redis, ILogger<RedisFixedWindow> logger)
{
    // 3- Redis runs a script as one step: count, and start the clock with the first request.
    private const string Script = """
        local count = redis.call('INCR', KEYS[1])
        if count == 1 then redis.call('PEXPIRE', KEYS[1], ARGV[1]) end
        return { count, redis.call('PTTL', KEYS[1]) }
        """;

    // Returns null when the request may pass, or the time until the next window.
    public async Task<TimeSpan?> TryAcquireAsync(string key, int limit, TimeSpan window)
    {
        try
        {
            var result = (RedisResult[])(await redis.GetDatabase().ScriptEvaluateAsync(
                Script, [key], [(long)window.TotalMilliseconds]))!;
            return (long)result[0] <= limit ? null : TimeSpan.FromMilliseconds((long)result[1]);
        }
        catch (RedisException ex)
        {
            // 4- A decision: when Redis is down, let the request pass. For a login you would refuse it.
            logger.LogWarning(ex, "Redis did not answer, the rate limit is off");
            return null;
        }
    }
}
