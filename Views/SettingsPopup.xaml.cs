using Microsoft.Maui.Controls.Xaml;
using Mopups.Pages;

namespace Mageki
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class SettingsPopup : PopupPage
    {
        public SettingsPopup(SettingsViewModel settingsViewModel)
        {
            InitializeComponent();
            BindingContext = settingsViewModel;
        }

        private void PortEntry_Unfocused(object? sender, FocusEventArgs e)
        {
            PortEntry.Text = ((SettingsViewModel)BindingContext).Port.ToString();
        }

        private void BorderlessEntry_HandlerChanged(object? sender, EventArgs e)
        {
            if (sender is not Entry entry) return;

#if ANDROID
            if (entry.Handler?.PlatformView is Android.Widget.EditText nativeEntry)
                nativeEntry.BackgroundTintList =
                    Android.Content.Res.ColorStateList.ValueOf(Android.Graphics.Color.Transparent);
#elif IOS || MACCATALYST
            if (entry.Handler?.PlatformView is UIKit.UITextField nativeEntry)
            {
                nativeEntry.BorderStyle = UIKit.UITextBorderStyle.None;
                nativeEntry.Layer.BorderWidth = 0;
            }
#elif WINDOWS
            if (entry.Handler?.PlatformView is Microsoft.UI.Xaml.Controls.TextBox nativeEntry)
            {
                nativeEntry.BorderThickness = new Microsoft.UI.Xaml.Thickness(0);
                // The focused template uses a separate thickness resource.
                nativeEntry.Resources["TextControlBorderThemeThickness"] = new Microsoft.UI.Xaml.Thickness(0);
                nativeEntry.Resources["TextControlBorderThemeThicknessFocused"] = new Microsoft.UI.Xaml.Thickness(0);
            }
#endif
        }

        protected override void OnDisappearing()
        {
            StaticIO.SetOptionButton(OptionButtons.Test, false);
            StaticIO.SetOptionButton(OptionButtons.Service, false);
            ((SettingsViewModel)BindingContext).RaisePropertyChanged(nameof(SettingsViewModel.TestState));
            ((SettingsViewModel)BindingContext).RaisePropertyChanged(nameof(SettingsViewModel.ServiceState));
            base.OnDisappearing();
        }
    }
}
