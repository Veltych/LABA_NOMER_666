using LABA_NOMER_666;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
public delegate void MetricEventHandler(MetricEventArgs e);

namespace LABA_NOMER_666
{
    public class MetricData(string metricName, double value, double threshold, DateTime timestamp)
    {
        // Название метрики
        public string MetricName { get; } = metricName ?? throw new
        ArgumentNullException(nameof(metricName));
        // Зарегистрированное значение
        public double Value { get; } = value;
        // Критический порог
        public double Threshold { get; } = threshold;
        public DateTime Timestamp { get; } = timestamp;
        public override string ToString()
        {
            return $"Metric: {MetricName}, Value: {Value} (Threshold: {Threshold})";
        }
    }

    public class MetricEventArgs(string eventType, MetricData data) : EventArgs
    {
        public string EventType { get; } = eventType ?? throw new
        ArgumentNullException(nameof(eventType));
        public MetricData Data { get; } = data ?? throw new
        ArgumentNullException(nameof(data));
    }

    public class EventMonitor
    {
        // Событие (Event) — это ключевой элемент паттерна Observer в C#
        public event MetricEventHandler? OnMetricExceeded;
        public void CheckMetric(string metricName, double value, double threshold)
        {
            Console.WriteLine($"[Monitor]: Checking {metricName} ({value} vs {threshold})");
            if (value > threshold)
            {
                //ЗДЕСЬ ВАМ НУЖНО СОЗДАТЬ ДАННЫЕ МЕТРИКИ (eventData)
                // Вместо цикла foreach в методе Notify, мы просто вызываем событие.
                // ?.Invoke проверяет, есть ли подписчики.
                var eventData = new MetricData(
                    metricName: metricName,
                    value: value,
                    threshold: threshold,
                    timestamp: DateTime.Now
                    ) ;
                OnMetricExceeded?.Invoke(new MetricEventArgs(eventType: metricName +
                "_Exceeded", data: eventData));
            }
        }
    }
}
