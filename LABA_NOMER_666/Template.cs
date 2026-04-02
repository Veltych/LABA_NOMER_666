using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LABA_NOMER_666
{
    public abstract class EventHandlerBase
    {
        protected IFormatStrategy _formatStrategy; //текущая стратегия
        protected EventHandlerBase(IFormatStrategy strategy)
        {
            _formatStrategy = strategy;
        }
        //Метод установки стратегии
        public void SetStrategy(IFormatStrategy strategy)
        {
            _formatStrategy = strategy;
        }

        // Данный метод определит последовательность вызовов
        //Обратите внимание на сигнатуру
        public void ProcessEvent(MetricEventArgs e)
        {
            var message = FormatMessage(e.EventType, e.Data); //форматируем по стратегии
            SendMessage(message); //отправляем уведомление
            LogResult(); //логируем результат (опционально)
        }
        protected abstract string FormatMessage(string type, MetricData data);
        protected abstract void SendMessage(string message);
        protected virtual void LogResult() { }
    }

    public class ConsoleEventHandler : EventHandlerBase
    {
        public ConsoleEventHandler(IFormatStrategy strategy) : base(strategy) { }

        protected override string FormatMessage(string type, MetricData data)
        {
            string message = $"{type} {data.MetricName} = {data.Value} {data.Threshold}";
            return _formatStrategy.Format(message, data.Timestamp);
        }

        protected override void SendMessage(string message)
        {
            Console.WriteLine($"sand (писок типо) {message}");
        }

        protected override void LogResult()
        {
            base.LogResult();
            Console.WriteLine($"[LOG]: Message sand ()pisochek {DateTime.Now}");
        }
    }
}
