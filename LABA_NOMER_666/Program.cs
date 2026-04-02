using LABA_NOMER_666;

EventMonitor monitor = new EventMonitor();
monitor.OnMetricExceeded += e => Console.WriteLine($"metrica {e.Data.MetricName} is prevyshena");

var consoleTextHandler = new ConsoleEventHandler(new TextFormatStrategy());
var consoleJsonHandler = new ConsoleEventHandler(new JsonFormatStrategy());

monitor.OnMetricExceeded += consoleTextHandler.ProcessEvent;
monitor.OnMetricExceeded += consoleJsonHandler.ProcessEvent;

Console.WriteLine("Проверка метрик\n");

Console.WriteLine("--- Проверка CPU Usage ---");
monitor.CheckMetric("CPU_Usage", 85.5, 80.0);

Console.WriteLine("\n--- Проверка Memory Usage (в пределах нормы) ---");
monitor.CheckMetric("Memory_Usage", 60.0, 80.0);

Console.WriteLine("\n--- Проверка Disk Space ---");
monitor.CheckMetric("Disk_Space", 95.2, 90.0);

Console.WriteLine("\n--- Проверка Response Time ---");
monitor.CheckMetric("Response_Time", 2500.0, 1000.0);


var dynamicHandler = new ConsoleEventHandler(new TextFormatStrategy());
monitor.OnMetricExceeded += dynamicHandler.ProcessEvent;

Console.WriteLine("--- Используем TextFormatStrategy ---");
monitor.CheckMetric("Database_Connections", 150, 100);

dynamicHandler.SetStrategy(new JsonFormatStrategy());
Console.WriteLine("\n--- После смены на JsonFormatStrategy ---");
monitor.CheckMetric("Database_Connections", 155, 100);