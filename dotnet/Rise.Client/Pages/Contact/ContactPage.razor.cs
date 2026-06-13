namespace Rise.Client.Pages.Contact
{
	public partial class ContactPage
	{
		private string voorkeurCinema = ""; //doet een api call voor de voorkeur op te vragen van de user

        private bool IsLoading { get; set; } = true;

        private string? selectedCinema;

        protected override void OnInitialized()
        {
           try{
                IsLoading = true;
            if (!string.IsNullOrEmpty(voorkeurCinema))
            {
                selectedCinema = voorkeurCinema;
            }
           }finally{
                IsLoading = false;
           }
        }

        private void ShowCinemaInfo(string cinema)
        {
            selectedCinema = cinema;
        }
    }
}
