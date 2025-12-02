using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContaCorrente.Application.Services
{
    public interface IKafkaProducerService
    {
        Task PublishAsync(string topic, object message);
    }
}
