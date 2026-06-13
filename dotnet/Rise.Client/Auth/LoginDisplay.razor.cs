using Microsoft.AspNetCore.Components.WebAssembly.Authentication;

namespace Rise.Client.Auth
{
    public partial class LoginDisplay
    {
        public void BeginLogOut()
        {
            Navigation.NavigateToLogout("authentication/logout?returnUrl=/home");
        }

    
    } 
}