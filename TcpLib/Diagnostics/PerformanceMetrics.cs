using System;
using System.Collections.Generic;
using System.Linq;

namespace TcpLib.Diagnostics
{
    /// <summary>
    /// Tracks performance metrics for message transmission and reception.
    /// </summary>
    public class PerformanceMetrics
    {
        private readonly object _lockObj = new object();
        private readonly Dictionary<string, MetricData> _metrics = new Dictionary<string, MetricData>();

        public void RecordMessageSent(int messageSize)
        {
            RecordMetric("MessagesSent", 1);
            RecordMetric("BytesSent", messageSize);
        }

        public void RecordMessageReceived(int messageSize)
        {
            RecordMetric("MessagesReceived", 1);
            RecordMetric("BytesReceived", messageSize);
        }

        public void RecordMessageLatency(long latencyMs)
        {
            RecordMetric("MessageLatencyMs", latencyMs);
        }

        public void RecordConnectionCreated()
        {
            RecordMetric("ConnectionsCreated", 1);
        }

        public void RecordConnectionClosed()
        {
            RecordMetric("ConnectionsClosed", 1);
        }

        public void RecordError(string errorType)
        {
            RecordMetric($"Errors_{errorType}", 1);
        }

        public void RecordMetric(string metricName, long value)
        {
            lock (_lockObj)
            {
                if (!_metrics.ContainsKey(metricName))
                {
                    _metrics[metricName] = new MetricData { Name = metricName };
                }

                var metric = _metrics[metricName];
                metric.Count++;
                metric.Total += value;
                metric.LastValue = value;
                metric.LastRecorded = DateTime.Now;

                if (value > metric.Maximum)
                {
                    metric.Maximum = value;
                }
                if (metric.Minimum == 0 || value < metric.Minimum)
                {
                    metric.Minimum = value;
                }
            }
        }

        public MetricData GetMetric(string metricName)
        {
            lock (_lockObj)
            {
                return _metrics.ContainsKey(metricName)
                    ? _metrics[metricName].Clone()
                    : null;
            }
        }

        public Dictionary<string, MetricData> GetAllMetrics()
        {
            lock (_lockObj)
            {
                return _metrics.ToDictionary(x => x.Key, x => x.Value.Clone());
            }
        }

        public void Reset()
        {
            lock (_lockObj)
            {
                _metrics.Clear();
            }
        }

        public void ResetMetric(string metricName)
        {
            lock (_lockObj)
            {
                _metrics.Remove(metricName);
            }
        }

        public override string ToString()
        {
            lock (_lockObj)
            {
                var lines = new List<string> { "=== Performance Metrics ===" };
                foreach (var metric in _metrics.Values.OrderBy(x => x.Name))
                {
                    lines.Add(metric.ToString());
                }
                lines.Add("========================");
                return string.Join(Environment.NewLine, lines);
            }
        }

        public class MetricData
        {
            public string Name { get; set; }
            public long Count { get; set; }
            public long Total { get; set; }
            public long Maximum { get; set; }
            public long Minimum { get; set; }
            public long LastValue { get; set; }
            public DateTime LastRecorded { get; set; }

            public double Average => Count > 0 ? (double)Total / Count : 0;

            public MetricData Clone()
            {
                return new MetricData
                {
                    Name = this.Name,
                    Count = this.Count,
                    Total = this.Total,
                    Maximum = this.Maximum,
                    Minimum = this.Minimum,
                    LastValue = this.LastValue,
                    LastRecorded = this.LastRecorded
                };
            }

            public override string ToString()
            {
                return $"{Name,-30} Count: {Count,8} Total: {Total,12} Avg: {Average,12:F2} Min: {Minimum,8} Max: {Maximum,8}";
            }
        }
    }
}