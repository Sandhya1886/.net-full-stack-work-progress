using HttpResponseHandler.Services;
using HttpResponseHandler.Exceptions;

namespace HttpResponseHandler;

class Program
{
    static void Main(string[] args)
    {
        HttpResponseService service = new HttpResponseService();

        while (true)
        {
            Console.WriteLine("\n========================================");
            Console.WriteLine("       HTTP RESPONSE HANDLING SYSTEM");
            Console.WriteLine("========================================");
            Console.WriteLine("1. Simulate Successful Response");
            Console.WriteLine("2. Simulate Redirection Response");
            Console.WriteLine("3. Simulate Client-Side Error");
            Console.WriteLine("4. Simulate Server-Side Error");
            Console.WriteLine("5. Enter Custom HTTP Status Code");
            Console.WriteLine("6. Display Request History");
            Console.WriteLine("7. Display Response Statistics");
            Console.WriteLine("0. Exit");
            Console.Write("Enter your choice: ");

            if (!int.TryParse(Console.ReadLine(), out int choice))
            {
                Console.WriteLine("Please enter a valid menu option.");
                continue;
            }

            if (choice == 0)
            {
                Console.WriteLine("Thank you for using HTTP Response Handling System.");
                break;
            }

            if (choice == 6)
            {
                service.DisplayHistory();
                continue;
            }

            if (choice == 7)
            {
                service.DisplayStatistics();
                continue;
            }

            int statusCode = 0;

            switch (choice)
            {
                case 1:
                    Console.WriteLine("\nSuccessful Status Codes:");
                    Console.WriteLine("200 - OK");
                    Console.WriteLine("201 - Created");
                    Console.WriteLine("202 - Accepted");
                    Console.WriteLine("204 - No Content");
                    Console.Write("Enter status code: ");
                    break;

                case 2:
                    Console.WriteLine("\nRedirection Status Codes:");
                    Console.WriteLine("301 - Moved Permanently");
                    Console.WriteLine("302 - Found");
                    Console.WriteLine("303 - See Other");
                    Console.WriteLine("304 - Not Modified");
                    Console.WriteLine("307 - Temporary Redirect");
                    Console.WriteLine("308 - Permanent Redirect");
                    Console.Write("Enter status code: ");
                    break;

                case 3:
                    Console.WriteLine("\nClient Error Status Codes:");
                    Console.WriteLine("400 - Bad Request");
                    Console.WriteLine("401 - Unauthorized");
                    Console.WriteLine("403 - Forbidden");
                    Console.WriteLine("404 - Not Found");
                    Console.WriteLine("405 - Method Not Allowed");
                    Console.WriteLine("408 - Request Timeout");
                    Console.WriteLine("409 - Conflict");
                    Console.WriteLine("422 - Unprocessable Content");
                    Console.WriteLine("429 - Too Many Requests");
                    Console.Write("Enter status code: ");
                    break;

                case 4:
                    Console.WriteLine("\nServer Error Status Codes:");
                    Console.WriteLine("500 - Internal Server Error");
                    Console.WriteLine("501 - Not Implemented");
                    Console.WriteLine("502 - Bad Gateway");
                    Console.WriteLine("503 - Service Unavailable");
                    Console.WriteLine("504 - Gateway Timeout");
                    Console.Write("Enter status code: ");
                    break;

                case 5:
                    Console.Write("Enter any HTTP status code: ");
                    break;

                default:
                    Console.WriteLine("Invalid menu choice.");
                    continue;
            }

            if (!int.TryParse(Console.ReadLine(), out statusCode))
            {
                Console.WriteLine("Invalid status code.");
                continue;
            }

            ExecuteRequest(service, statusCode);
        }
    }

    static void ExecuteRequest(HttpResponseService service, int statusCode)
    {
        string requestUrl = "/api/sample-resource";

        try
        {
            service.ProcessRequest(statusCode, requestUrl);
        }
        catch (UnauthorizedException ex) when (ex.StatusCode == 401)
        {
            Console.WriteLine("\nAuthentication required!");
            service.DisplayException(ex);
        }
        catch (TooManyRequestsException ex) when (ex.StatusCode == 429)
        {
            Console.WriteLine("\nRate limit exceeded!");
            service.DisplayException(ex);
        }
        catch (ServiceUnavailableException ex) when (ex.StatusCode == 503)
        {
            Console.WriteLine("\nService is temporarily unavailable!");
            service.DisplayException(ex);
        }
        catch (GatewayTimeoutException ex) when (ex.StatusCode == 504)
        {
            Console.WriteLine("\nGateway timeout occurred!");
            service.DisplayException(ex);
        }
        catch (RedirectionException ex)
        {
            Console.WriteLine("\nRedirection response received!");
            service.DisplayException(ex);
        }
        catch (ClientErrorException ex)
        {
            Console.WriteLine("\nClient-side error occurred!");
            service.DisplayException(ex);
        }
        catch (ServerErrorException ex)
        {
            Console.WriteLine("\nServer-side error occurred!");
            service.DisplayException(ex);
        }
        catch (HttpResponseException ex)
        {
            Console.WriteLine("\nHTTP response exception!");
            service.DisplayException(ex);
        }
        catch (ArgumentOutOfRangeException ex)
        {
            Console.WriteLine("\nUnsupported HTTP status code!");
            Console.WriteLine(ex.Message);
        }
        catch (Exception ex)
        {
            Console.WriteLine("\nUnexpected error!");
            Console.WriteLine(ex.Message);
        }
    }
}