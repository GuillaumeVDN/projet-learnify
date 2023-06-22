using System.Collections.Generic;

namespace Utils {
    public static class DictionaryExtension {
        public static string Log<TKey, TValue>(this Dictionary<TKey, TValue> dictionary) {
            var result = "{ ";
            foreach (var pair in dictionary) {
                result += pair.Key + " = " + pair.Value + ", ";
            }
            result += "}";
            return result;
        }
    }
}
