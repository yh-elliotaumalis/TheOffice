
using TheOffice.Application.Interfaces.Repositories;
using TheOffice.Application.Interfaces.Services;
using TheOffice.Domain.Entities;

namespace TheOffice.Application.Services
{
    public class InvoiceService(
        IInvoiceRepository invoiceRepository,
        IProjectRepository projectRepository)
        : IInvoiceService
    {
        public async Task<IEnumerable<Invoice>> GetAllAsync()
        {
            
                return await invoiceRepository.GetAllAsync();
        }

        public async Task<Invoice?> GetByIdAsync(int id)
        {
            var invoice = await invoiceRepository.GetByIdAsync(id);

            return invoice;
        }

        public async Task<IEnumerable<Invoice>> GetByCustomerIdAsync(int customerId)
        {
            return await invoiceRepository.GetByCustomerIdAsync(customerId);
        }

        public async Task<decimal> GetReportedHoursAsync(int projectId)
        {
            var project = await projectRepository.GetByIdAsync(projectId);

            if (project == null)
            {
                throw new ArgumentException("Projektet hittades inte.");
            }

            return await invoiceRepository.GetReportedHoursAsync(projectId);
        }

        public async Task<Invoice> AddAsync(Invoice invoice)
        {
            if (invoice.CustomerId <= 0)
            {
                throw new ArgumentException("Välj en kund.");
            }

            if (invoice.ProjectId <= 0)
            {
                throw new ArgumentException("Välj ett projekt.");
            }

            if (invoice.HourlyRate <= 0 ||
                invoice.HourlyRate != Math.Round(invoice.HourlyRate, 2))
            {
                throw new ArgumentException(
                    "Ange ett timpris över 0 med högst två decimaler.");
            }

            if (invoice.DateSent == default ||
                invoice.DeadLine == default)
            {
                throw new ArgumentException(
                    "Ange fakturadatum och förfallodatum.");
            }

            if (invoice.DeadLine < invoice.DateSent)
            {
                throw new ArgumentException(
                    "Förfallodatum får inte vara före fakturadatum.");
            }

            var project = await projectRepository.GetByIdAsync(
                invoice.ProjectId);

            if (project == null ||
                project.CustomerId != invoice.CustomerId)
            {
                throw new ArgumentException(
                    "Projektet måste tillhöra den valda kunden.");
            }

            var hours = await invoiceRepository.GetReportedHoursAsync(
                invoice.ProjectId);

            if (hours <= 0)
            {
                throw new ArgumentException(
                    "Projektet har ingen registrerad arbetstid.");
            }

            invoice.TotalAmount = Math.Round(
                hours * invoice.HourlyRate,
                2,
                MidpointRounding.AwayFromZero);

            if (invoice.TotalAmount <= 0)
            {
                throw new ArgumentException(
                    "Fakturabeloppet måste vara över 0.");
            }

            invoice.InvoiceNumber =
                "INV-" + Guid.NewGuid().ToString("N").ToUpper();

            invoice.IsPaid = false;

            return await invoiceRepository.AddAsync(invoice);
        }

        public async Task UpdateAsync(Invoice invoice)
        {
            await invoiceRepository.UpdateAsync(invoice);
        }

        public async Task DeleteAsync(int id)
        {
            await invoiceRepository.DeleteAsync(id);
        }
    }
}