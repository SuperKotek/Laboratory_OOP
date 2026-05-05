using Laboratory1.Resources;
using System.ComponentModel;

namespace Laboratory1.Services
{
    public class LocalizationManager : INotifyPropertyChanged
    {
        public static LocalizationManager Instance { get; } = new();
        private LocalizationManager() { }

        public event PropertyChangedEventHandler? PropertyChanged;
        public void OnCultureChanged() => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(null));

        // Основные строки
        public string AppTitle => Strings.AppTitle;
        public string TabDefault => Strings.TabDefault;
        public string TabTwoWay => Strings.TabTwoWay;
        public string TabOneTime => Strings.TabOneTime;
        public string TabOneWay => Strings.TabOneWay;
        public string TabTriggers => Strings.TabTriggers;
        public string LanguageLabel => Strings.LanguageLabel;
        public string BtnIncrement => Strings.BtnIncrement;
        public string MsgUpdated => Strings.MsgUpdated;

        // DefaultBindingView
        public string DefaultBinding_Title => Strings.DefaultBinding_Title;
        public string DefaultBinding_TextBoxInfo => Strings.DefaultBinding_TextBoxInfo;
        public string DefaultBinding_ElementNameTitle => Strings.DefaultBinding_ElementNameTitle;
        public string DefaultBinding_Placeholder => Strings.DefaultBinding_Placeholder;

        // TwoWayBindingView
        public string TwoWayBinding_Placeholder => Strings.TwoWayBinding_Placeholder;

        // TriggersView
        public string TriggersView_Title => Strings.TriggersView_Title;
        public string TriggersView_PropertyTrigger => Strings.TriggersView_PropertyTrigger;
        public string TriggersView_HoverButton => Strings.TriggersView_HoverButton;
        public string TriggersView_DataTrigger => Strings.TriggersView_DataTrigger;
        public string TriggersView_CheckBox => Strings.TriggersView_CheckBox;
        public string TriggersView_DataTriggerTextInactive => Strings.TriggersView_DataTriggerTextInactive;
        public string TriggersView_DataTriggerTextActive => Strings.TriggersView_DataTriggerTextActive;
        public string TriggersView_EventTrigger => Strings.TriggersView_EventTrigger;
        public string TriggersView_ClickButton => Strings.TriggersView_ClickButton;
        public string TriggersView_MultiDataTrigger => Strings.TriggersView_MultiDataTrigger;
        public string TriggersView_ConditionA => Strings.TriggersView_ConditionA;
        public string TriggersView_ConditionB => Strings.TriggersView_ConditionB;
        public string TriggersView_MultiTriggerTextInactive => Strings.TriggersView_MultiTriggerTextInactive;
        public string TriggersView_MultiTriggerTextActive => Strings.TriggersView_MultiTriggerTextActive;
    }
}