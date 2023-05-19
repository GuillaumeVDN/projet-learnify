using System;

namespace Utils {
    
    /** A mutable property that can be watched for changes */
    public class WatchableProperty<T> {
        
        /** The current value of this property */
        public T Value {
            get => _value;
            set {
                var previous = _value;
                _value = value;
                OnChange?.Invoke(previous, value);
            }
        }
        private T _value;
        
        /** An event that's called when the value of this property changes */
        public event Action<T, T> OnChange;

        /** Create a new watchable property with the given value */
        public WatchableProperty(T value) {
            _value = value;
        }
        
    }
    
}
