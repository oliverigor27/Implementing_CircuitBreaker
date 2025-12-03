using ClientApi.Http;
using Polly;
using Polly.CircuitBreaker;
using Polly.Extensions.Http;
using Polly.Retry;
using Polly.Timeout;

namespace ClientApi;

public static class Polly
{
    private static AsyncRetryPolicy<HttpResponseMessage> RetryPolicy()
    {
        return HttpPolicyExtensions
            .HandleTransientHttpError()
            .WaitAndRetryAsync(retryCount: 3,
                sleepDurationProvider: retry => TimeSpan.FromMilliseconds(200 * retry)
        );
    }

    private static AsyncTimeoutPolicy<HttpResponseMessage> TimeoutPolicy()
    {
        return Policy.TimeoutAsync<HttpResponseMessage>(2);
    }

    private static AsyncCircuitBreakerPolicy<HttpResponseMessage> CircuitBreakerPolicy()
    {
        return HttpPolicyExtensions
            .HandleTransientHttpError()
            .CircuitBreakerAsync(
                handledEventsAllowedBeforeBreaking: 3,
                durationOfBreak: TimeSpan.FromSeconds(15)
        );   
    }

    public static IServiceCollection AddPollyServices(this IServiceCollection services)
    { 
        services.AddHttpClient<EmailClient>(options =>
        {
            options.BaseAddress = new Uri("");
        }).AddPolicyHandler(RetryPolicy())
        .AddPolicyHandler(TimeoutPolicy())
        .AddPolicyHandler(CircuitBreakerPolicy());
        return services;
    }
}
