using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using TheOffice.Application.Interfaces.Services;
using TheOffice.Domain.Entities;
using TheOffice.Infrastructure.Data;

namespace TheOffice.Web.Components.Pages;

public partial class Bookings
{
    [CascadingParameter]
    private Task<AuthenticationState> authenticationState { get; set; } = default!;
    private readonly IBookingService _bookingService;
    private readonly UserManager<ApplicationUser> _userManager;
    private List<Booking>? MyBookings;

    private int? currentEmployeeId;
    private int? currentCustomerId;
    public Bookings(IBookingService bookingService, UserManager<ApplicationUser> userManager)
    {
        _bookingService = bookingService;
        _userManager = userManager;
    }

    protected override async Task OnInitializedAsync()
    {
        var authUser = (await authenticationState).User;
        var user = await _userManager.GetUserAsync(authUser);
        currentEmployeeId = user?.EmployeeId;
        currentCustomerId = user?.CustomerId;

        if (authUser.IsInRole("Admin"))
        {
            MyBookings = (await _bookingService.GetAllAsync()).ToList();
        }
        else if (currentEmployeeId is not null)
        {
            MyBookings = (await _bookingService.GetByEmployeeIdAsync(currentEmployeeId.Value)).ToList();
        }
        else if (currentCustomerId is not null)
        {
            MyBookings = (await _bookingService.GetByCustomerIdAsync(currentCustomerId.Value)).ToList();
        } else
        {
            MyBookings = new List<Booking>();
        }

        MyBookings = MyBookings.Where(b => b.StartTime >= DateTime.Now || (b.StartTime <= DateTime.Now && b.EndTime >= DateTime.Now)).ToList();

        await base.OnInitializedAsync();
    }
}
