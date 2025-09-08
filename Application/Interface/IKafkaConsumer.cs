using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interface
{
    public interface IKafkaConsumer
    {
        //Task ConsumeOnceAsync(string topic, string groupId, CancellationToken cancellationToken = default);
        Task ConsumeAsync(string topic, string groupId, CancellationToken cancellationToken = default);
    }
}
