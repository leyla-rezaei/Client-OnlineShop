using Microsoft.AspNetCore.Components;
using MudBlazor;
using OnlineShop.Shared.Modules.Parties.Dto;
using OnlineShop.Shared.Services;
using System.ComponentModel.DataAnnotations;

namespace OnlineShop.Shared.Components.Parties
{
    public partial class AddressForm
    {
        [Inject] private PartyService PartyService { get; set; } = default!;

        [Parameter] public Guid? PartyId { get; set; }

        //ui model
        [Parameter] public List<PartyAddressResponseDto> Addresses { get; set; } = new();
        [Parameter] public EventCallback<List<PartyAddressResponseDto>> OnAddressesChanged { get; set; }

        private PartyAddressResponseDto? editAddr;
        private MudForm? formRef;
        private bool isSaving = false;

        //create
        private void StartAdd()
        {
            editAddr = new PartyAddressResponseDto
            {
                Id = Guid.Empty //detect create
            };
        }
        //edit
        private void EditAddress(PartyAddressResponseDto addr)
        {
            editAddr = new PartyAddressResponseDto
            {
                Id = addr.Id,
                City = addr.City,
                AddressLine = addr.AddressLine,
                PostalCode = addr.PostalCode,
                CountryCode = addr.CountryCode,
                IsPrimary = addr.IsPrimary
            };
        }
        //save (add / update)
        private async Task SaveAddress()
        {
            if (editAddr == null || !PartyId.HasValue || formRef == null)
                return;

            await formRef.Validate();
            if (!formRef.IsValid)
                return;

            isSaving = true;

            //optimistic ui: temporary change in ui before API call
            var backupList = Addresses.Select(a => new PartyAddressResponseDto
            {
                Id = a.Id,
                City = a.City,
                AddressLine = a.AddressLine,
                PostalCode = a.PostalCode,
                CountryCode = a.CountryCode,
                IsPrimary = a.IsPrimary
            }).ToList();

            if (editAddr.Id != Guid.Empty)
            {
                // Update
                var updateCommand = ToUpdateCommand(PartyId.Value, editAddr);
                var index = Addresses.FindIndex(a => a.Id == editAddr.Id);
                if (index >= 0) Addresses[index] = editAddr;

                try
                {
                    await PartyService.UpdateAddressAsync(PartyId.Value, editAddr.Id, updateCommand);
                }
                catch
                {
                    //revert ui on error
                    Addresses = backupList;
                    throw;
                }
            }
            else
            {
                //add
                var addCommand = new AddAddressCommand
                {
                    City = editAddr.City,
                    AddressLine = editAddr.AddressLine,
                    PostalCode = editAddr.PostalCode,
                    CountryCode = editAddr.CountryCode,
                    IsPrimary = editAddr.IsPrimary
                };

                //optimistic ui: add temporary with Guid.Empty
                var tempAddr = new PartyAddressResponseDto
                {
                    Id = Guid.NewGuid(),
                    City = editAddr.City,
                    AddressLine = editAddr.AddressLine,
                    PostalCode = editAddr.PostalCode,
                    CountryCode = editAddr.CountryCode,
                    IsPrimary = editAddr.IsPrimary
                };
                Addresses.Add(tempAddr);

                try
                {
                    await PartyService.AddAddressAsync(PartyId.Value, addCommand);
                    //sync: replace the actual id returned from the server (if needed)
                    Addresses = await PartyService.GetAddressesAsync(PartyId.Value);
                }
                catch
                {
                    //revert ui on error
                    Addresses = backupList;
                    throw;
                }
            }

            editAddr = null;
            isSaving = false;

            await OnAddressesChanged.InvokeAsync(Addresses);
        }

        //delete
        private async Task DeleteAddress(PartyAddressResponseDto addr)
        {
            if (!PartyId.HasValue)
                return;

            var backupList = Addresses.ToList(); //optimistic ui

            Addresses.Remove(addr);
            await OnAddressesChanged.InvokeAsync(Addresses);

            try
            {
                await PartyService.RemoveAddressAsync(PartyId.Value, addr.Id);
            }
            catch
            {
                Addresses = backupList; //revert on failure
                await OnAddressesChanged.InvokeAsync(Addresses);
                throw;
            }
        }

        //set primary
        private async Task SetPrimary(PartyAddressResponseDto addr)
        {
            if (!PartyId.HasValue)
                return;

            var backupList = Addresses.Select(a => new PartyAddressResponseDto
            {
                Id = a.Id,
                City = a.City,
                AddressLine = a.AddressLine,
                PostalCode = a.PostalCode,
                CountryCode = a.CountryCode,
                IsPrimary = a.IsPrimary
            }).ToList();

            //optimistic ui
            foreach (var a in Addresses)
                a.IsPrimary = a.Id == addr.Id;

            await OnAddressesChanged.InvokeAsync(Addresses);

            try
            {
                await PartyService.SetPrimaryAddressAsync(PartyId.Value, addr.Id);
            }
            catch
            {
                //revert
                Addresses = backupList;
                await OnAddressesChanged.InvokeAsync(Addresses);
                throw;
            }
        }

        //helpers
        private void CancelEdit() => editAddr = null;
        //mapper for update address command
        private static UpdateAddressCommand ToUpdateCommand(Guid partyId, PartyAddressResponseDto dto)
        {
            return new UpdateAddressCommand
            {
                PartyId = partyId,
                AddressId = dto.Id,
                City = dto.City,
                AddressLine = dto.AddressLine,
                PostalCode = dto.PostalCode,
                CountryCode = dto.CountryCode,
                IsPrimary = dto.IsPrimary
            };
        }
    }
}
