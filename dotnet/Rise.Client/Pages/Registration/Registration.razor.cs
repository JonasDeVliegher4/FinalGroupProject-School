using Microsoft.AspNetCore.Components;
using Rise.Shared.Users;
using Rise.Shared.Cinemas;
using System.ComponentModel.DataAnnotations;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using Serilog;
using Rise.Shared.UsersRegistration;
using Rise.Client.Auth;

namespace Rise.Client.Pages.Registration
{
    public partial class Registration
    {
        [Inject]
        private IRegistrationService? RegService { get; set; }
        [Inject] ICinemaService? CinemaService { get; set; }
        [Inject] NavigationManager? NavigationManager { get; set; }


        private UserModel user = new UserModel();
        private string confirmPassword = string.Empty;
        private List<CinemaDto.Index> cinemas = new();

        protected override async Task OnInitializedAsync()
        {
            
            await LoadCinemasAsync();
            Log.Information("Cinemas loaded successfully.");
        }

        // private bool IsValidPassword(string password)
        // {
        //     var wwpolicy = new System.Text.RegularExpressions.Regex(@"^(?=.*[!@#$%^&*])(?=.*[a-z])(?=.*[A-Z])(?=.*\d).+$");
        //     return wwpolicy.IsMatch(password) && password.Length >= 6;
        // }


        private async Task LoadCinemasAsync()
        {
            try
            {
                if (CinemaService != null)
                {
                    cinemas = (await CinemaService.GetIndexAsync()).ToList();
                }
                else
                {
                    Log.Error("CinemaService is null.");
                }
            }
            catch (Exception ex)
            {
                Log.Error($"Error fetching cinemas: {ex.Message}");
            }
        }

        private async Task HandleValidSubmit()
        {
            if (user.Password != confirmPassword)
            {
                Log.Warning("Passwords do not match.");
                // Optional: Show a toast or feedback to the user
                Log.Information("Passwords matchen niet.");
                return;
            }

            var registerDto = new AccountDto
            {
                Email = user.Email,
                Password = user.Password,
                PreferredCinema = user.PreferredCinema
            };

            // Call the registration service to send the data to the backend
            await RegService.AddUserAsync(registerDto)
                .ContinueWith(task =>
                {
                    if (task.IsFaulted)
                    {
                        Log.Error($"Error tijdens registratie: {task.Exception?.GetBaseException().Message}");
                    }
                    else
                    {
                        Log.Information("User registratie succesvol.");
                        NavigationManager.NavigateTo("/authentication/login");
                    }
                });
        }


        public class UserModel
        {
            [Required(ErrorMessage = "Email is verplicht!")]
            [EmailAddress(ErrorMessage = "Geef een geldig emailadres op!")]
            public string Email { get; set; }

            [Required(ErrorMessage = "Wachtwoord is verplicht.")]
            [StringLength(100, ErrorMessage = "Het wachtwoord moet minimaal {2} tekens lang zijn.", MinimumLength = 6)]
            [RegularExpression(@"^(?=.*[!@#$%^&*])(?=.*[a-z])(?=.*[A-Z])(?=.*\d).+$", 
            ErrorMessage = "Het wachtwoord moet minimaal 1 speciaal teken, 1 hoofdletter, 1 kleine letter en 1 cijfer bevatten.")]
            public string Password { get; set; }

            [Required(ErrorMessage = "Kies een cinema.")]
            public int PreferredCinema { get; set; }
        }

        public class CinemaModel
        {
            [JsonPropertyName("id")]
            public string Id { get; set; }

            [JsonPropertyName("name")]
            public string Name { get; set; }
        }

    }
}