using Microsoft.AspNetCore.Components;
using OnlineShop.Shared.Modules.Parties.Dto;

namespace OnlineShop.Shared.Components.Parties
{
    public partial class AddressForm
    {
      
        [Parameter] public Guid? PartyId { get; set; }
        [Parameter] public List<AddAddressCommand> Addresses { get; set; } = new();
        [Parameter] public EventCallback<List<AddAddressCommand>> OnAddressesChanged { get; set; }
        private AddAddressCommand? editAddr;

        //private void StartAdd() => editAddr = new AddAddressCommand();
        private void StartAdd()
        {
            editAddr = new AddAddressCommand
            {
                Id = Guid.NewGuid()
            };
        }

        private void EditAddress(AddAddressCommand addr) => editAddr = new AddAddressCommand
        {
            Id = addr.Id,
            City = addr.City,
            AddressLine = addr.AddressLine,
            PostalCode = addr.PostalCode,
            CountryCode = addr.CountryCode,
            IsPrimary = addr.IsPrimary
        };

        private async Task SaveAddress()
        {
            if (editAddr == null) return;
            var existing = Addresses.FirstOrDefault(a => a.Id == editAddr.Id);
            if (existing != null) Addresses.Remove(existing);

            Addresses.Add(editAddr);
            editAddr = null;
            await OnAddressesChanged.InvokeAsync(Addresses);
        }

        private void DeleteAddress(AddAddressCommand addr)
        {
            Addresses.Remove(addr);
            OnAddressesChanged.InvokeAsync(Addresses);
        }

        private void CancelEdit() => editAddr = null;
    }
}
