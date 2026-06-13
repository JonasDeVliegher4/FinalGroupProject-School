using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Rise.Shared.Tickets;
using Serilog;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Rise.Client.Pages.TicketOverview.Components
{
    public partial class TicketDetails
    {
        private List<TicketDto>? tickets { get; set; }
        private bool IsLoading { get; set; } = true;
        private string? authId;
        
        // Dictionary to hold open/close state for each ticket (simulating IsOpen)
        private Dictionary<int, bool> ticketStates = new();

        [Inject] private ITicketService TicketService { get; set; }
        [Inject] private AuthenticationStateProvider AuthenticationStateProvider { get; set; }

        protected override async Task OnInitializedAsync()
        {
            try
            {
                IsLoading = true;

                // Retrieve the authentication state
                var authState = await AuthenticationStateProvider.GetAuthenticationStateAsync();
                var user = authState.User;

                // Check if the user is authenticated
                if (user.Identity != null && user.Identity.IsAuthenticated)
                {
                    // Extract the authId from the authenticated user's claims
                    authId = user.FindFirst(c => c.Type == "sub")?.Value;

                    if (!string.IsNullOrEmpty(authId))
                    {
                        // Fetch the tickets for the authenticated user
                        tickets = (await TicketService.GetTicketsByAuthIdAsync(authId))?.ToList();
                        
                        // Initialize the state for each ticket (all tickets initially closed)
                        if (tickets != null)
                        {
                            foreach (var ticket in tickets)
                            {
                                ticketStates[ticket.Id] = false;  // All tickets are initially closed
                            }
                        }
                    }
                }
                else
                {
                    tickets = new List<TicketDto>();
                }
            }
            catch (Exception ex)
            {
                Log.Error($"Error loading tickets: {ex.Message}");
                tickets = new List<TicketDto>();
            }
            finally
            {
                IsLoading = false;
            }
        }

        // Method to toggle the state (open/close) of the ticket details
        private void ToggleTicket(int ticketId)
        {
            if (ticketStates.ContainsKey(ticketId))
            {
                ticketStates[ticketId] = !ticketStates[ticketId];
            }
        }
    }
}
