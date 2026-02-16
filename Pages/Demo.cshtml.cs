using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Asp.Net_26._01Without_LLM.Pages.Models;
using Microsoft.EntityFrameworkCore;

namespace Asp.Net_26._01Without_LLM.Pages
{
    public class DemoModel : PageModel
    {
        private readonly CoworkingContext _context;

        public DemoModel(CoworkingContext context)
        {
            _context = context;
        }

        public IList<ClientBookingData> ClientBookingsWithPaymentStatus { get; set; } = new List<ClientBookingData>();

        public async Task OnGetAsync()
        {
            // Получаем данные о клиентах и их бронированиях с платежами
            var clientsWithBookings = await _context.Clients
                .Include(c => c.Bookings)
                    .ThenInclude(b => b.Workspace)
                .Include(c => c.Bookings)
                    .ThenInclude(b => b.Payments)
                .ToListAsync();

            foreach (var client in clientsWithBookings)
            {
                var clientData = new ClientBookingData
                {
                    ClientId = client.Id,
                    ClientName = client.Type == ClientType.Company ? client.CompanyName ?? client.FirstName + " " + client.LastName : client.FirstName + " " + client.LastName,
                    ClientEmail = client.Email,
                    Bookings = new List<BookingData>()
                };

                foreach (var booking in client.Bookings)
                {
                    var bookingData = new BookingData
                    {
                        BookingId = booking.Id,
                        WorkspaceName = booking.Workspace.Name,
                        WorkspaceType = booking.Workspace.Type.ToString(),
                        StartDateTime = booking.StartDateTime,
                        EndDateTime = booking.EndDateTime,
                        BookingStatus = booking.Status.ToString(),
                        TotalCost = booking.TotalCost,
                        PaymentStatuses = booking.Payments.Select(p => p.Status.ToString()).ToList()
                    };

                    clientData.Bookings.Add(bookingData);
                }

                ClientBookingsWithPaymentStatus.Add(clientData);
            }
        }

        public class ClientBookingData
        {
            public int ClientId { get; set; }
            public string ClientName { get; set; } = string.Empty;
            public string ClientEmail { get; set; } = string.Empty;
            public List<BookingData> Bookings { get; set; } = new List<BookingData>();
        }

        public class BookingData
        {
            public int BookingId { get; set; }
            public string WorkspaceName { get; set; } = string.Empty;
            public string WorkspaceType { get; set; } = string.Empty;
            public DateTime StartDateTime { get; set; }
            public DateTime EndDateTime { get; set; }
            public string BookingStatus { get; set; } = string.Empty;
            public decimal TotalCost { get; set; }
            public List<string> PaymentStatuses { get; set; } = new List<string>();
        }
    }
}