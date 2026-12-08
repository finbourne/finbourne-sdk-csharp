using System;
using System.Threading;

namespace Finbourne.Sdk.Extensions;

/// <summary>
/// Overriding configuration
/// </summary>
public class ConfigurationOptions
{
    private int? _rateLimitRetries;
    private int? _timeoutMs;
    private int? _numberOfRetries;
    private int? _retryBackoffMs;
    
    /// <summary/>
    public ConfigurationOptions()
    {
    }
    
    /// <summary/>
    /// <param name="timeoutMs"></param>
    public ConfigurationOptions(int? timeoutMs, int? rateLimitRetries)
    {
        RateLimitRetries = rateLimitRetries;
        TimeoutMs = timeoutMs;
    }

    /// <summary>
    /// The client timeout in milliseconds. Set to a non null value to override
    /// </summary>
    public int? TimeoutMs
    {
        get => _timeoutMs;
        set
        {
            if (value < 1)
            {
                throw new ArgumentException($"{nameof(TimeoutMs)} must be a positive integer between 1 and {int.MaxValue}");
            }
            _timeoutMs = value;
        }
    }
    
    /// <summary>
    /// The number of retries when being rate limited. Set to a non null value to override
    /// </summary>
    public int? RateLimitRetries
    {
        get => _rateLimitRetries;
        set
        {
            if (value < 0)
            {
                throw new ArgumentException($"{nameof(RateLimitRetries)} must be a positive integer between 0 and {int.MaxValue}");
            }
            _rateLimitRetries = value;
        }
    }

    /// <summary>
    /// The number of retries on retryable status codes (409, 503, 504). Set to a non null value to override
    /// </summary>
    public int? NumberOfRetries
    {
        get => _numberOfRetries;
        set
        {
            if (value < 0)
            {
                throw new ArgumentException($"{nameof(NumberOfRetries)} must be a positive integer between 0 and {int.MaxValue}");
            }
            _numberOfRetries = value;
        }
    }

    /// <summary>
    /// The fixed backoff duration in milliseconds between retries. Set to a non null value to override the default exponential backoff
    /// </summary>
    public int? RetryBackoffMs
    {
        get => _retryBackoffMs;
        set
        {
            if (value < 0)
            {
                throw new ArgumentException($"{nameof(RetryBackoffMs)} must be a positive integer between 0 and {int.MaxValue}");
            }
            _retryBackoffMs = value;
        }
    }

    /// <summary>
    /// Whether a method that returns a <see cref="System.IO.Stream"/> (e.g. a file download) streams the response
    /// body from the network instead of reading it all into a <see cref="System.IO.MemoryStream"/> first.
    /// Set to a non null value to override the client's setting, which is off by default.
    /// A streamed body can only be read once, isn't seekable, and holds a connection open until it is disposed.
    /// </summary>
    public bool? StreamDownloads { get; set; }
}