using Serilog.Core;
using Serilog.Events;
using System.Diagnostics;

namespace Common.Logging
{
    // Enriches log events with a TraceId property using System.Diagnostics.Activity
    public class TraceIdEnricher : ILogEventEnricher
    {
        public void Enrich(LogEvent logEvent, ILogEventPropertyFactory propertyFactory)
        {
            string traceId = Activity.Current?.TraceId.ToString() ?? "";

            if (string.IsNullOrWhiteSpace(traceId))
            {
                traceId = string.Empty;
            }

            var prop = propertyFactory.CreateProperty("TraceId", traceId);
            logEvent.AddOrUpdateProperty(prop);

            // Add a single-line exception property so templates can render exceptions on one line
            if (logEvent.Exception != null)
            {
                var single = logEvent.Exception.ToString().Replace("\r\n", " | ").Replace("\n", " | ");
                var exProp = propertyFactory.CreateProperty("ExceptionSingleLine", " " + single);
                logEvent.AddOrUpdateProperty(exProp);
            }
        }
    }
}
