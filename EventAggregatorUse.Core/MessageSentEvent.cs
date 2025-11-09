using Prism.Events;

namespace EventAggregatorUse.Core
{
    public class MessageSentEvent : PubSubEvent<string>
    {
    }
}
