using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MauiApp1.BaseClass;
using MauiApp1.Interfaces;
using models.Dtos.UserDtos;
using System.Diagnostics;

namespace MauiApp1.viewModel
{
    public partial class chooseEggViewModel: ObservableObject
    {
        private readonly UserDetailsInfoDto _userDetails;
        private IPopupService _popUp;

        public chooseEggViewModel(UserDetailsInfoDto userDetails)
        {
            _userDetails = userDetails;
            _popUp = AppService.GetService<IPopupService>();

        }
        [RelayCommand]
        public async Task choosedEgg(string eggBtn)
        {
            try
            {
                _userDetails.Pet_Type = eggBtn;
                var page = ((App)Application.Current).Services.GetRequiredService<taskAddition>();
                await Application.Current.MainPage.Navigation.PushAsync(page);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[Onboarding] Unable to save egg choice: {ex}");
                await _popUp.OpenUserAddedPopUp("We couldn’t save that choice. Please try again.", "Couldn’t continue");
            }
        }
    }
}
