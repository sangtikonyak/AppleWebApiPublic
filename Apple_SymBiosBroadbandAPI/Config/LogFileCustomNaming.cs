
using System.Globalization;

namespace SymBiosBroadbandAPI2.Config
{
    public class LogFileCustomNaming : BackgroundService
    {
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                var logPath = "Logs/";
                var files = Directory.GetFiles(logPath, "log-*.txt");

                int maxRetries = 3;
                int retryDelay = 1000; 

                foreach (var file in files)
                {
                    var dateTimePart = file.Substring(file.LastIndexOf('-') + 1).Replace(".txt", "");
                    DateTime dateTime;

                    if (!DateTime.TryParseExact(dateTimePart, "yyyyMMddHH", CultureInfo.InvariantCulture, DateTimeStyles.None, out dateTime))
                    {
                        Console.WriteLine($"Invalid datetime format for file: {file}");
                        continue;
                    }

                    var newFileName = Path.Combine(logPath, $"{dateTime:dd-MMM-HH-mm}.txt");

                    for (int attempt = 0; attempt < maxRetries; attempt++)
                    {
                        try
                        {
                            File.Move(file, newFileName);
                            break; // Break if the move was successful
                        }
                        catch (IOException ex)
                        {
                            if (attempt == maxRetries - 1)
                            {
                                Console.WriteLine($"File is still in use after {maxRetries} attempts: {file}. Error: {ex.Message}");
                            }
                            await Task.Delay(retryDelay); // Wait before retrying
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Error processing file {file}: {ex.Message}");
                            break; // Break on other exceptions
                        }
                    }
                }

                await Task.Delay(TimeSpan.FromHours(1),stoppingToken); //Check Every Hour
            }
        }
    }
}
