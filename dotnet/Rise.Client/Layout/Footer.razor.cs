using Microsoft.AspNetCore.Components;
using Rise.Shared.Cinemas;

namespace Rise.Client.Layout
{
    public partial class Footer
    {
        [Inject] ICinemaService CinemaService { get; set; }

        private List<CinemaDto.Detail>? cinemas;

        protected override async Task OnInitializedAsync()
        {
            cinemas = (await CinemaService.GetAllDetailsAsync()).ToList();
        }

        private string GetLogo(string? cinemaName)
        {
            return cinemaName switch
            {
                "Lumiere Antwerpen" => "Lumiere_Antwerpen_Logo.webp",
                "Lumiere Brugge" => "Lumiere_Brugge_Logo.webp",
                "Lumiere Mechelen" => "Lumiere_Mechelen_LogoSized.webp",
                "Cinema Cartoons" => "Lumiere_Cartoon_Logo.webp",
                _ => "Lumiere.webp" // Fallback logo
            };
        }
    }
}
