using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;

using MeteoriteTracker.Application.Configuration;
using MeteoriteTracker.Application.Interfaces;
using MeteoriteTracker.Application.Models;

using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace MeteoriteTracker.Infrastructure.Http;

public class ApiClient : IApiClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<ApiClient> _logger;

    private readonly ApiOptions _options;

    private static string? _lastETag;
    private static string? _lastModified;

    public ApiClient(HttpClient httpClient, ILogger<ApiClient> logger, IOptions<ApiOptions> options)
    {
        _httpClient = httpClient;
        _logger = logger;
        _options = options.Value;
    }

    public async Task<IReadOnlyCollection<MeteoriteResponse>?> FetchAllAsync(CancellationToken cancellationToken)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, _options.MeteoriteDataEndpoint);

        if (_lastETag != null)
        {
            request.Headers.IfNoneMatch.Add(new EntityTagHeaderValue(_lastETag));
        }
        if (_lastModified != null && DateTime.TryParse(_lastModified, out var lastModDate))
        {
            request.Headers.IfModifiedSince = lastModDate;
        }

        _logger.LogInformation("Отправка запроса по адресу {Endpoint}...", _options.MeteoriteDataEndpoint);
        var response = await _httpClient.SendAsync(request, cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotModified)
        {
            _logger.LogInformation("Данные не изменились на сервере (ETag совпал). Пропуск загрузки.");
            return null;
        }

        response.EnsureSuccessStatusCode();
        _lastETag = response.Headers.ETag?.Tag;
        _lastModified = response.Content.Headers.LastModified?.ToString();

        _logger.LogInformation("Получен новый ETag: {ETag}", _lastETag);

        var meteorites = await response.Content.ReadFromJsonAsync<IReadOnlyCollection<MeteoriteResponse>>(cancellationToken: cancellationToken);
        _logger.LogInformation("Загружено {Count} записей.", meteorites?.Count ?? 0);

        return meteorites;
    }
}