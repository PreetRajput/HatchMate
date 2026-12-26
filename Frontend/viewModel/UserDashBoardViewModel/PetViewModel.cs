using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HatchMate.Api;
using MauiApp1.BaseClass;
using MauiApp1.Interfaces;
using MauiApp1.Services;
using System.Diagnostics;
namespace MauiApp1.viewModel
{
    public partial class PetViewModel: ObservableObject
    {
        public ApiService _apiService;
        public Action<string>[] _ImageSetter;
        public Action<List<string>>[] _AnimationSetter;
        private CancellationTokenSource? _idleToken;
        private IPopupService _popUp;

        public PetViewModel(ApiService apiService)
        {
            _apiService = apiService;
            _popUp = AppService.GetService<IPopupService>();
            _ImageSetter = new Action<string>[]
             {
                       v => EmoteOne?.Image =v,
                       v => EmoteTwo?.Image =v,
                       v => EmoteThree?.Image =v,
                       v => EmoteFour?.Image =v,

                };
            _AnimationSetter = new Action<List<string>>[]
            {
                       v => EmoteOne?.Animation =v,
                       v => EmoteTwo?.Animation =v,
                       v => EmoteThree?.Animation =v,
                       v => EmoteFour?.Animation =v,
            };
        }

        [ObservableProperty]
        public partial string? PetImage { get; set; }

        [ObservableProperty]
        public partial int PetLevel { get; set; } = 0;
        [ObservableProperty]
        public Pet? emoteOne = new();
        
        [ObservableProperty]
        public Pet? emoteTwo = new();

        [ObservableProperty]
        public Pet? emoteThree = new();

        [ObservableProperty]
        public Pet? emoteFour = new();

        [ObservableProperty]
        public partial string? PetName {  get; set; }


        [RelayCommand]
        public async Task GetEmotes()
        {
           
            try
            {
                var petInfo = await _apiService.GetPetAsync();
                PetDto dto = new PetDto()
                {
                    Pet_Type = petInfo?.Pet_Type,
                    Pet_Level = petInfo?.Pet_Level ?? 0,
                };
                PetName = petInfo?.PetName;
                PetLevel = petInfo?.Pet_Level ?? 0;
                var emoteInfo = (await _apiService.GetAnimationAsync(dto))?.ToList();
                        for (int i = 0; i < Math.Min(_ImageSetter.Length, emoteInfo?.Count ?? 0); i++)
                    {
                            
                           _ImageSetter[i](emoteInfo[i]?.Icon);
                           _AnimationSetter[i](emoteInfo[i]?.Animation?.ToList() ?? new List<string>());
                    }
                _= IdleAnimation();
            }
            catch(Exception e)
            {
                Debug.WriteLine($"[Pet] Unable to load pet animations: {e}");
                await _popUp.OpenUserAddedPopUp("We couldn’t load your pet right now. Check your connection and try again.", "Pet unavailable");
                return;
            }

        }
        public async Task IdleAnimation()
        {

            _idleToken?.Cancel();
            _idleToken = new CancellationTokenSource();
            var token = _idleToken.Token;

            if (EmoteOne?.Animation == null || EmoteOne.Animation.Count == 0)
                return;

            try
            {
                while (!token.IsCancellationRequested)
                {
                    foreach (var frame in EmoteOne.Animation)
                    {
                        token.ThrowIfCancellationRequested();
                        PetImage = frame;
                        await Task.Delay(100, token);
                    }
                }
            }
            catch (OperationCanceledException) { /* expected */ }
            catch (Exception e)
            {
                Debug.WriteLine($"[Pet] Idle animation failed: {e}");
                await _popUp.OpenUserAddedPopUp("Your pet is taking a tiny pause. Try the emote again in a moment.", "Animation paused");
            }
        }

        [RelayCommand]
        public async Task PlayAnimation(Pet pet)
        {
            // Stop idle
            _idleToken?.Cancel();
            _idleToken = null;

            try
            {
                if (pet?.Animation != null && pet.Animation.Count > 0)
                {
                    foreach (var frame in pet.Animation)
                    {
                        await Task.Delay(100);
                        PetImage = frame;
                    }
                }
            }
            catch (Exception e)
            {
                Debug.WriteLine($"[Pet] Emote animation failed: {e}");
                await _popUp.OpenUserAddedPopUp("That emote missed its cue. Please try again.", "Animation paused");
            }
            finally
            {
                // Resume idle
                _ = IdleAnimation();
            }
        }
    }
    public partial class Pet : ObservableObject
    {
        [ObservableProperty]
        public partial string? Image { get; set; } = "pets/default_img.png";
        [ObservableProperty]
        public partial List<string>? Animation { get; set; }
    }
}
