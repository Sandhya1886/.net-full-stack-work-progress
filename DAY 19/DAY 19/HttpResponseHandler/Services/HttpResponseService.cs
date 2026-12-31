using HttpResponseHandler.Models;
using HttpResponseHandler.Exceptions;

namespace HttpResponseHandler.Services;

public class HttpResponseService
{
    private static int totalRequests;
    private static int successfulResponses;
    private static int redirectionResponses;
    private static int clientSideErrors;
    private static int serverSideErrors;

    private readonly List<string> requestHistory = new();

    public string RequestUrl { get; private set; } = "";

    public ApiResponse? ProcessRequest()
    {
        Console.Write("Enter HTTP status code: ");

        if (!int.TryParse(Console.ReadLine(), out int code))
        {
            Console.WriteLine("Invalid status code.");
            return null;
        }

        return ProcessRequest(code, "/api/sample");
    }

    public ApiResponse? ProcessRequest(int statusCode, string requestUrl)
    {
        RequestUrl = requestUrl;
        totalRequests++;

        try
        {
            ApiResponse response = HandleResponse(statusCode);

            if (statusCode >= 200 && statusCode < 300)
                successfulResponses++;
            else if (statusCode >= 300 && statusCode < 400)
                redirectionResponses++;

            requestHistory.Add($"{statusCode} - {response.StatusName}");
            DisplayResponse(response);

            return response;
        }
        catch (RedirectionException ex)
        {
            redirectionResponses++;
            requestHistory.Add($"{ex.StatusCode} - {ex.StatusName}");
            throw;
        }
        catch (ClientErrorException ex)
        {
            clientSideErrors++;
            requestHistory.Add($"{ex.StatusCode} - {ex.StatusName}");
            throw;
        }
        catch (ServerErrorException ex)
        {
            serverSideErrors++;
            requestHistory.Add($"{ex.StatusCode} - {ex.StatusName}");
            throw;
        }
        catch (HttpResponseException)
        {
            throw;
        }
        finally
        {
            Console.WriteLine("\nRequest execution completed.");
            Console.WriteLine($"Request execution timestamp: {DateTime.Now}");
            Console.WriteLine($"Total number of processed requests: {totalRequests}");
            Console.WriteLine("----------------------------------------");
        }
    }

    public ApiResponse HandleResponse(int statusCode)
    {
        switch (statusCode)
        {
            case 200:
                return CreateResponse(200, "OK", "Request successful.", new { Result = "Data retrieved successfully." });

            case 201:
                return CreateResponse(201, "Created", "Resource created successfully.", new { Id = 101 });

            case 202:
                return CreateResponse(202, "Accepted", "Request accepted for processing.", null);

            case 204:
                return CreateResponse(204, "No Content", "Request successful. No content returned.", null);

            case 301:
                throw new MovedPermanentlyException(RequestUrl, RedirectRequest(301));

            case 302:
                throw new FoundRedirectException(RequestUrl, RedirectRequest(302));

            case 303:
                throw new SeeOtherException(RequestUrl, RedirectRequest(303));

            case 304:
                return CreateResponse(304, "Not Modified",
                    "Resource not modified. Reusing cached response.",
                    new { CachedData = "Previously stored resource data" });

            case 307:
                throw new TemporaryRedirectException(RequestUrl, RedirectRequest(307));

            case 308:
                throw new PermanentRedirectException(RequestUrl, RedirectRequest(308));

            case 400:
                if (!ValidateRequest())
                    throw new BadRequestException(RequestUrl);
                throw new BadRequestException(RequestUrl);

            case 401:
                if (!AuthenticateUser())
                    throw new UnauthorizedException(RequestUrl);
                throw new UnauthorizedException(RequestUrl);

            case 403:
                if (!AuthorizeUser())
                    throw new ForbiddenException(RequestUrl);
                throw new ForbiddenException(RequestUrl);

            case 404:
                if (!FindResource())
                    throw new NotFoundException(RequestUrl);
                throw new NotFoundException(RequestUrl);

            case 405:
                throw new MethodNotAllowedException(RequestUrl);

            case 408:
                throw new RequestTimeoutException(RequestUrl);

            case 409:
                throw new ConflictException(RequestUrl);

            case 422:
                throw new UnprocessableContentException(RequestUrl);

            case 429:
                throw new TooManyRequestsException(RequestUrl);

            case 500:
                throw new InternalServerErrorException(RequestUrl);

            case 501:
                throw new HttpResponseHandler.Exceptions.NotImplementedException(RequestUrl);

            case 502:
                throw new BadGatewayException(RequestUrl);

            case 503:
                throw new ServiceUnavailableException(RequestUrl);

            case 504:
                throw new GatewayTimeoutException(RequestUrl);

            default:
                throw new ArgumentOutOfRangeException(
                    nameof(statusCode),
                    statusCode,
                    "Unsupported HTTP status code.");
        }
    }

    private ApiResponse CreateResponse(
        int code, string name, string message, object? data)
    {
        return new ApiResponse(code, name, message, data, DateTime.Now);
    }

    public bool ValidateRequest()
    {
        return !string.IsNullOrWhiteSpace(RequestUrl);
    }

    public bool AuthenticateUser()
    {
        // Mock authentication result.
        return false;
    }

    public bool AuthorizeUser()
    {
        // Mock authorization result.
        return false;
    }

    public bool FindResource()
    {
        // Mock resource lookup result.
        return false;
    }

    public string RedirectRequest(int statusCode)
    {
        return statusCode switch
        {
            301 => "/api/v2/profile",
            302 => "/login",
            303 => "/api/profile/confirmation",
            307 => "/api/temporary-resource",
            308 => "/api/v2/resource",
            _ => "/api/redirected-resource"
        };
    }

    public void DisplayResponse(ApiResponse response)
    {
        Console.WriteLine("\nHTTP RESPONSE");
        Console.WriteLine($"Status Code : {response.StatusCode}");
        Console.WriteLine($"Status Name : {response.StatusName}");
        Console.WriteLine($"Message     : {response.Message}");
        Console.WriteLine($"Data        : {response.Data ?? "No data"}");
        Console.WriteLine($"Timestamp   : {response.Timestamp}");
    }

    public void DisplayException(HttpResponseException ex)
    {
        Console.WriteLine("\nHTTP EXCEPTION");
        Console.WriteLine($"Status Code : {ex.StatusCode}");
        Console.WriteLine($"Status Name : {ex.StatusName}");
        Console.WriteLine($"Request URL : {ex.RequestUrl}");
        Console.WriteLine($"Message     : {ex.Message}");
        Console.WriteLine($"Timestamp   : {ex.Timestamp}");

        if (ex is RedirectionException redirect)
        {
            Console.WriteLine($"New Location: {redirect.RedirectUrl}");

            if (redirect.StatusCode == 307 || redirect.StatusCode == 308)
                Console.WriteLine("HTTP method is preserved during this redirect.");
        }
    }

    public void DisplayHistory()
    {
        Console.WriteLine("\nREQUEST HISTORY");

        if (requestHistory.Count == 0)
        {
            Console.WriteLine("No requests processed yet.");
            return;
        }

        foreach (string item in requestHistory)
            Console.WriteLine(item);
    }

    public (int TotalRequests, int SuccessfulResponses,
        int RedirectionResponses, int ClientSideErrors,
        int ServerSideErrors) GetResponseStatistics()
    {
        return (
            totalRequests,
            successfulResponses,
            redirectionResponses,
            clientSideErrors,
            serverSideErrors
        );
    }

    public void DisplayStatistics()
    {
        var stats = GetResponseStatistics();

        Console.WriteLine("\nRESPONSE STATISTICS");
        Console.WriteLine($"Total Requests          : {stats.TotalRequests}");
        Console.WriteLine($"Successful Responses    : {stats.SuccessfulResponses}");
        Console.WriteLine($"Redirection Responses   : {stats.RedirectionResponses}");
        Console.WriteLine($"Client-Side Errors      : {stats.ClientSideErrors}");
        Console.WriteLine($"Server-Side Errors      : {stats.ServerSideErrors}");
    }
}