using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Reflection;
using Newtonsoft.Json;

namespace Laboratory1.Services
{
    public class LocalizationService : INotifyPropertyChanged
    {
        public static LocalizationService Instance { get; } = new();
        private LocalizationService() { }

        public event PropertyChangedEventHandler? PropertyChanged;

        private Dictionary<string, string> _translations = new();

        public void LoadCulture(string cultureCode)
        {
            var lang = cultureCode.Split('-')[0].ToLower();
            var resourceName = $"Laboratory1.Resources.Translations.lang.{lang}.json";

            using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(resourceName);
            if (stream == null) return;

            using var reader = new StreamReader(stream);
            var json = reader.ReadToEnd();
            _translations = JsonConvert.DeserializeObject<Dictionary<string, string>>(json) ?? new();

            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(null));
        }

        public string this[string key] => _translations.GetValueOrDefault(key, key);

        public string AppTitle => this["app.title"];
        public string LanguageLabel => this["app.languageLabel"];
        public string TabDefault => this["app.tabDefault"];
        public string TabTwoWay => this["app.tabTwoWay"];
        public string TabOneTime => this["app.tabOneTime"];
        public string TabOneWay => this["app.tabOneWay"];
        public string TabTriggers => this["app.tabTriggers"];
        public string BtnIncrement => this["app.btnIncrement"];
        public string MsgUpdated => this["app.msgUpdated"];
        public string DefaultBinding_Title => this["defaultBinding.title"];
        public string DefaultBinding_TextBoxInfo => this["defaultBinding.textBoxInfo"];
        public string DefaultBinding_ElementNameTitle => this["defaultBinding.elementNameTitle"];
        public string DefaultBinding_Placeholder => this["defaultBinding.placeholder"];
        public string TwoWayBinding_Title => this["twoWayBinding.title"];
        public string TwoWayBinding_VMLabel => this["twoWayBinding.vmLabel"];
        public string TwoWayBinding_Placeholder => this["twoWayBinding.placeholder"];
        public string OneTimeBinding_Title => this["oneTimeBinding.title"];
        public string OneTimeBinding_Description => this["oneTimeBinding.description"];
        public string OneWayBinding_Title => this["oneWayBinding.title"];
        public string OneWayBinding_Description => this["oneWayBinding.description"];
        public string TriggersView_Title => this["triggersView.title"];
        public string TriggersView_PropertyTrigger => this["triggersView.propertyTrigger"];
        public string TriggersView_HoverButton => this["triggersView.hoverButton"];
        public string TriggersView_DataTrigger => this["triggersView.dataTrigger"];
        public string TriggersView_CheckBox => this["triggersView.checkBox"];
        public string TriggersView_DataTriggerTextInactive => this["triggersView.dataTriggerTextInactive"];
        public string TriggersView_DataTriggerTextActive => this["triggersView.dataTriggerTextActive"];
        public string TriggersView_EventTrigger => this["triggersView.eventTrigger"];
        public string TriggersView_ClickButton => this["triggersView.clickButton"];
        public string TriggersView_MultiDataTrigger => this["triggersView.multiDataTrigger"];
        public string TriggersView_ConditionA => this["triggersView.conditionA"];
        public string TriggersView_ConditionB => this["triggersView.conditionB"];
        public string TriggersView_MultiTriggerTextInactive => this["triggersView.multiTriggerTextInactive"];
        public string TriggersView_MultiTriggerTextActive => this["triggersView.multiTriggerTextActive"];
    }
}