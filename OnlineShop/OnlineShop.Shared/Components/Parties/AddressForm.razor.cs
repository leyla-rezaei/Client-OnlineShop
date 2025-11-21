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

        private void StartAdd() => editAddr = new AddAddressCommand { Id = Guid.NewGuid() };

        private void EditAddress(AddAddressCommand addr) => editAddr = new AddAddressCommand
        {
            Id = addr.Id,
            City = addr.City,
            AddressLine = addr.AddressLine,
            PostalCode = addr.PostalCode,
            CountryCode = addr.CountryCode,
            IsPrimary = addr.IsPrimary
        };

        private void DeleteAddress(AddAddressCommand addr)
        {
            Addresses.Remove(addr);
            OnAddressesChanged.InvokeAsync(Addresses);
        }

        protected override void OnParametersSet()
        {
            if (editAddr != null && !Addresses.Contains(editAddr))
            {
                Addresses.Add(editAddr);
                editAddr = null; 
                OnAddressesChanged.InvokeAsync(Addresses);
            }
        }
    }
}
