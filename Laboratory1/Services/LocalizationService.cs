using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text.Json;

namespace Laboratory1.Services
{
    public class LocalizationService : INotifyPropertyChanged
    {
        public static LocalizationService Instance { get; } = new();
        private LocalizationService() { }

        public event PropertyChangedEventHandler? PropertyChanged;

        private Dictionary<string, string> _translations = new();

        // Метод загрузки файла перевода
        public void LoadCulture(string cultureCode)
        {
            var lang = cultureCode.Split('-')[0].ToLower(); // "ru-RU" -> "ru"
            var resourceName = $"Laboratory1.Resources.lang.{lang}.json";

            using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(resourceName);
            if (stream == null) return;

            using var reader = new StreamReader(stream);
            var json = reader.ReadToEnd();

            try
            {
                _translations = JsonSerializer.Deserialize<Dictionary<string, string>>(json) ?? new();
            }
            catch
            {
                _translations = new();
            }

            // Мгновенное обновление всего UI
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(null));
        }

        // Вспомогательный метод для получения текста
        public string Get(string key) => _translations.TryGetValue(key, out var val) ? val : key;

        // === Свойства для привязки в XAML ===
        public string AppTitle => Get("AppTitle");
        public string LanguageLabel => Get("LanguageLabel");
        public string TabDefault => Get("TabDefault");
        public string TabTwoWay => Get("TabTwoWay");
        public string TabOneTime => Get("TabOneTime");
        public string TabOneWay => Get("TabOneWay");
        public string TabTriggers => Get("TabTriggers");
        public string BtnIncrement => Get("BtnIncrement");
        public string MsgUpdated => Get("MsgUpdated");
        public string DefaultBinding_Title => Get("DefaultBinding_Title");
        public string DefaultBinding_TextBoxInfo => Get("DefaultBinding_TextBoxInfo");
        public string DefaultBinding_ElementNameTitle => Get("DefaultBinding_ElementNameTitle");
        public string DefaultBinding_Placeholder => Get("DefaultBinding_Placeholder");
        public string TwoWayBinding_Title => Get("TwoWayBinding_Title");
        public string TwoWayBinding_VMLabel => Get("TwoWayBinding_VMLabel");
        public string TwoWayBinding_Placeholder => Get("TwoWayBinding_Placeholder");
        public string OneTimeBinding_Title => Get("OneTimeBinding_Title");
        public string OneTimeBinding_Description => Get("OneTimeBinding_Description");
        public string OneWayBinding_Title => Get("OneWayBinding_Title");
        public string OneWayBinding_Description => Get("OneWayBinding_Description");
        public string TriggersView_Title => Get("TriggersView_Title");
        public string TriggersView_PropertyTrigger => Get("TriggersView_PropertyTrigger");
        public string TriggersView_HoverButton => Get("TriggersView_HoverButton");
        public string TriggersView_DataTrigger => Get("TriggersView_DataTrigger");
        public string TriggersView_CheckBox => Get("TriggersView_CheckBox");
        public string TriggersView_DataTriggerTextInactive => Get("TriggersView_DataTriggerTextInactive");
        public string TriggersView_DataTriggerTextActive => Get("TriggersView_DataTriggerTextActive");
        public string TriggersView_EventTrigger => Get("TriggersView_EventTrigger");
        public string TriggersView_ClickButton => Get("TriggersView_ClickButton");
        public string TriggersView_MultiDataTrigger => Get("TriggersView_MultiDataTrigger");
        public string TriggersView_ConditionA => Get("TriggersView_ConditionA");
        public string TriggersView_ConditionB => Get("TriggersView_ConditionB");
        public string TriggersView_MultiTriggerTextInactive => Get("TriggersView_MultiTriggerTextInactive");
        public string TriggersView_MultiTriggerTextActive => Get("TriggersView_MultiTriggerTextActive");
    }
}