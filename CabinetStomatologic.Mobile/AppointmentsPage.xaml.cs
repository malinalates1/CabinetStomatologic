using System.Collections.ObjectModel;
using CabinetStomatologic.Mobile.Models;
using CabinetStomatologic.Mobile.Services;

namespace CabinetStomatologic.Mobile;

public partial class AppointmentsPage : ContentPage
{
    public ObservableCollection<Appointment> Appointments { get; set; } = new();

    public AppointmentsPage()
    {
        InitializeComponent();
        BindingContext = this;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        var service = new AppointmentService();
        var list = await service.GetAppointments();

        Appointments.Clear();
        foreach (var a in list)
            Appointments.Add(a);
    }
}
