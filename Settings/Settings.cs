using System;

namespace ArenaRandomizer.Settings
{
    public class ArenaSettings
    {
        public bool Enabled { get; set; } = new();
    }

    public class SaveSettings
    {
        public bool Aspid_Arena { get; set; } = new();
        public bool Glowing_Womb { get; set; } = new();
        public T GetVariable<T>(string propertyName) {
            var property = typeof(SaveSettings).GetProperty(propertyName);
            if (property == null) {
                throw new ArgumentException($"Property '{propertyName}' not found in SaveSettings class.");
            }
            return (T)property.GetValue(this);
        }

        public void SetVariable<T>(string propertyName, T value) {
            var property = typeof(SaveSettings).GetProperty(propertyName);
            if (property == null) {
                throw new ArgumentException($"Property '{propertyName}' not found in SaveSettings class.");
            }
            property.SetValue(this, value);
        }
    }
}