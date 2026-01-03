using BaseAppSettings;
using Microsoft.AspNetCore.Http;
using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace ShippingRatePortal.Application.Middleware
{
    public class HttpLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly string _logDirectory;

        public HttpLoggingMiddleware(RequestDelegate next, string logDirectory)
        {
            _next = next;
            _logDirectory = logDirectory;
        }

        public async Task Invoke(HttpContext context)
        {
            var request = context.Request;
            var response = context.Response;

            // Log request
            // Log request
            var requestBody = await FormatRequestBody(request);
            var requestLog = $"[{DateTime.UtcNow}] - {request.Method} {request.Path}{request.QueryString} - Request Body: {requestBody}";
            LogToFile(requestLog);

            // Buffer the response
            var originalBodyStream = response.Body;
            using var responseBody = new MemoryStream();
            response.Body = responseBody;

            await _next(context);

            // Log response
            responseBody.Seek(0, SeekOrigin.Begin);
            var responseText = await new StreamReader(responseBody).ReadToEndAsync();
            var responseLog = $"[{DateTime.UtcNow}] - Status Code: {response.StatusCode}, Body: {responseText}";
            LogToFile(responseLog);

            responseBody.Seek(0, SeekOrigin.Begin);
            await responseBody.CopyToAsync(originalBodyStream);
        }
        private async Task<string> FormatRequestBody(HttpRequest request)
        {
            if (request.ContentLength != null && request.ContentLength > 0 &&
                request.ContentType != null && request.ContentType.Contains("application/json"))
            {
                // Read and return request body content
                var originalRequestBody = request.Body;
                try
                {
                    using var reader = new StreamReader(originalRequestBody);
                    var body = await reader.ReadToEndAsync();
                    var requestBodyStream = new MemoryStream(Encoding.UTF8.GetBytes(body));
                    request.Body = requestBodyStream; // Replace the original request body stream
                    return body;
                }
                finally
                {
                    if (request.Body == null)
                    {
                        //if it has been reset
                        request.Body = originalRequestBody; // Restore the original request body stream
                    }
                }
                //// Read and return request body content
                //using var reader = new StreamReader(request.Body);
                //var body = await reader.ReadToEndAsync();
                //request.Body.Seek(0, SeekOrigin.Begin); // Reset the stream position for further processing
                //return body;
            }

            return "(Request body is empty or not JSON)";
        }
        private void LogToFile(string logMessage)
        {
            var logFilePath = GetLogFilePath();
            try
            {
                // Extract directory path from the full file path
                var logDirectory = Path.GetDirectoryName(logFilePath);

                // Create the directory if it doesn't exist
                if (!string.IsNullOrEmpty(logDirectory) && !Directory.Exists(logDirectory))
                {
                    Directory.CreateDirectory(logDirectory);
                }

                using var writer = new StreamWriter(logFilePath, append: true, encoding: Encoding.UTF8);
                writer.WriteLine(logMessage);
            }
            catch (Exception ex)
            {
                // Handle logging errors
                Console.WriteLine($"Error logging to file: {ex.DetailErrorLog()}");
            }
        }

        private string GetLogFilePath()
        {
            var currentDate = DateTime.UtcNow.Date;
            var logFileName = $"log_{currentDate:yyyy-MM-dd}.txt";
            return Path.Combine(_logDirectory, logFileName);
        }
    }

}