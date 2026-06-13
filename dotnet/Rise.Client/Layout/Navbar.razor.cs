namespace Rise.Client.Layout
{
    public partial class Navbar
    {
        private bool isMenuOpen = false;

        private void ToggleMenu()
        {
            isMenuOpen = !isMenuOpen;
        }

        private void OnMenuStateChanged(bool state)
        {
            isMenuOpen = state;
        }
    }
}
