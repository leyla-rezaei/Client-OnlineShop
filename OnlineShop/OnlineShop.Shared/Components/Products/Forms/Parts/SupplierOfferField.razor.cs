using Microsoft.AspNetCore.Components;
using MudBlazor;
using OnlineShop.Shared.Modules.Products.Dto.Contracts;
using OnlineShop.Shared.Services.Products;

namespace OnlineShop.Shared.Components.Products.Forms.Parts;

public partial class SupplierOfferField
{
    [Parameter] public Guid ProductId { get; set; }
    [Parameter] public Guid VariantId { get; set; }
    [Parameter] public EventCallback OnChanged { get; set; }

    [Inject] private ProductVariantsService VariantService { get; set; } = default!;

    private string _partyId = "";
    private string _vendorSku = "";
    private decimal _cost = 0m;
    private string _currency = "USD";
    private List<SupplierOfferDto> _offers = new();

    private Stack<List<SupplierOfferDto>> _undoStack = new();
    private Stack<List<SupplierOfferDto>> _redoStack = new();

    private string _sortBy = "UnitCost";
    private string SortBy
    {
        get => _sortBy;
        set
        {
            _sortBy = value;
            ApplySorting();
        }
    }

    private bool _canUndo => _undoStack.Any();
    private bool _canRedo => _redoStack.Any();

    protected override async Task OnParametersSetAsync()
    {
        await LoadOffersAsync();
    }

    private async Task LoadOffersAsync()
    {
        if (VariantId == Guid.Empty)
        {
            _offers = new List<SupplierOfferDto>();
            return;
        }

        var variant = await VariantService.GetVariantAsync(ProductId, VariantId);
        _offers = variant?.SupplierOffers?.ToList() ?? new List<SupplierOfferDto>();
        ApplySorting();
    }

    private void SaveStateForUndo()
    {
        _undoStack.Push(_offers.Select(o => o).ToList());
        _redoStack.Clear();
    }

    private void Undo()
    {
        if (!_canUndo) return;
        _redoStack.Push(_offers);
        _offers = _undoStack.Pop();
    }

    private void Redo()
    {
        if (!_canRedo) return;
        _undoStack.Push(_offers);
        _offers = _redoStack.Pop();
    }


    private void ApplySorting()
    {
        _offers = _sortBy switch
        {
            "UnitCost" => _offers.OrderBy(o => o.UnitCost).ToList(),
            "LastOfferedAt" => _offers.OrderByDescending(o => o.LastOfferedAt ?? DateTime.MinValue).ToList(),
            _ => _offers
        };
    }


    private async Task AddOffer()
    {
        if (VariantId == Guid.Empty)
            return;

        if (!Guid.TryParse(_partyId, out var pid))
            return;

        if (_cost < 0)
            return;


        var req = new UpsertSupplierOfferRequest(
            SupplierPartyId: pid,
            VendorSku: string.IsNullOrWhiteSpace(_vendorSku) ? null : _vendorSku,
            UnitCost: _cost,
            Currency: _currency,
            MinOrderQty: null,
            LeadTimeDays: null,
            IsPreferred: false,
            LastOfferedAt: null
        );

        var id = await VariantService.UpsertSupplierOfferAsync(ProductId, VariantId, req);
        if (id.HasValue)
        {
            SaveStateForUndo();
            await LoadOffersAsync();
            if (OnChanged.HasDelegate) await OnChanged.InvokeAsync();

            _partyId = "";
            _vendorSku = "";
            _cost = 0m;
            _currency = "USD";
        }

    }

    private async Task DeleteOffer(Guid id)
    {
        if (VariantId == Guid.Empty)
            return;


        var ok = await VariantService.RemoveSupplierOfferAsync(ProductId, VariantId, id);
        if (ok)
        {
            SaveStateForUndo();
            await LoadOffersAsync();
            if (OnChanged.HasDelegate) await OnChanged.InvokeAsync();
        }
    }
}
