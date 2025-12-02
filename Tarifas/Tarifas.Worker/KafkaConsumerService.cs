using Confluent.Kafka;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tarifas.Worker
{
    public class KafkaConsumerService
    {
        private readonly ConsumerConfig _config;

        public KafkaConsumerService(IConfiguration config)
        {
            _config = new ConsumerConfig
            {
                BootstrapServers = config["Kafka:BootstrapServers"],
                GroupId = "tarifas-worker",
                AutoOffsetReset = AutoOffsetReset.Earliest,
                EnableAutoCommit = true
            };
        }

        public IConsumer<Ignore, string> CreateConsumer()
        {
            return new ConsumerBuilder<Ignore, string>(_config).Build();
        }
    }
}
