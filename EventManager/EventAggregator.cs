using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace SequenceTracker
{
    internal class EventAggregator : IEventAggregator
    {
        private static readonly EventAggregator _Instance = new EventAggregator();
        public static EventAggregator Instance
        {   
            get
            {
                return _Instance;
            }
        }

        private readonly Dictionary<Type, List<Delegate>> _subscribers
            = new Dictionary<Type, List<Delegate>>();

        private readonly object _lock = new object();

        public void Subscribe<T>(Action<T> handler)
        {
            if (handler == null)
            {
                throw new ArgumentNullException(nameof(handler));
            }

            lock (_lock)
            {
                Type eventType = typeof(T);

                if (!_subscribers.ContainsKey(eventType))
                {
                    _subscribers[eventType] = new List<Delegate>();
                }

                _subscribers[eventType].Add(handler);

                Debug.WriteLine($"Event Subscribed | {DateTime.Now} | {eventType.Name} | " + $"Handler Count [{_subscribers[eventType].Count}]");
            }

            
        }
        public void Unsubscribe<T>(Action<T> handler)
        {
            if (handler == null)
            {
                throw new ArgumentNullException(nameof(handler));
            }

            lock (_lock)
            {
                Type eventType = typeof(T);

                if (_subscribers.ContainsKey(eventType))
                {
                    _subscribers[eventType].Remove(handler);

                    if (_subscribers[eventType].Count == 0)
                    {
                        _subscribers.Remove(eventType);
                    }
                }
            }
        }
        public void Publish<T>(T eventData)
        {
            List<Delegate> handlers = new List<Delegate>();

            lock (_lock)
            {
                Type eventType = typeof(T);

                if (!_subscribers.ContainsKey(eventType))
                {
                    return;
                }

                handlers = _subscribers[eventType].ToList();

                Debug.WriteLine($"Event Published | {DateTime.Now} | {eventType.Name} | " +  $"Handler Count [{handlers.Count}]");
            }

            foreach (Delegate handler in handlers)
            {
                ((Action<T>)handler)(eventData);
                Debug.WriteLine($"Handler | {handler.Method.Name}");
            }
        }
    }
}
