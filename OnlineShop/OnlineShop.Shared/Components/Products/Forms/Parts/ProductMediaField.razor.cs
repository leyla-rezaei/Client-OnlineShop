using Microsoft.AspNetCore.Components;
using OnlineShop.Shared.Modules.Products.Dto.Contracts;
using OnlineShop.Shared.Services.Products;
using MudBlazor;

namespace OnlineShop.Shared.Components.Products.Forms.Parts
{
    public partial class ProductMediaField
    {
        [Inject] private ProductMediaCategoriesService MediaService { get; set; } = default!;
        [Parameter] public Guid? ProductId { get; set; }

        private List<MediaListItemDto> Medias = new();
        private Dictionary<Guid, bool> MediaPrimaryValues = new();

        //undo /redo stacks
        private Stack<List<MediaListItemDto>> UndoStack = new();
        private Stack<List<MediaListItemDto>> RedoStack = new();
        private ProductMediaField? _mediaFieldRef;
        protected override async Task OnInitializedAsync()
        {
            if (!ProductId.HasValue) return;

            var list = await MediaService.ListMediaAsync(ProductId.Value);
            Medias = list ?? new List<MediaListItemDto>();
            MediaPrimaryValues = Medias.ToDictionary(m => m.Id, m => m.IsPrimary);
            SaveStateForUndo();
        }

        private async Task AddMediaAsync()
        {
            if (!ProductId.HasValue) return;

            var request = new AddMediaRequest(ProductId.Value,
                                              "https://via.placeholder.com/150",
                                              "Image",
                                              false,
                                              Medias.Count + 1,
                                              null,
                                              null);

            var id = await MediaService.AddMediaAsync(ProductId.Value, request);
            if (id.HasValue)
            {
                var media = new MediaListItemDto(id.Value, ProductId.Value, request.Url, request.MediaType, request.IsPrimary, request.SortOrder, request.Alt, request.Caption);
                Medias.Add(media);
                MediaPrimaryValues[media.Id] = media.IsPrimary;
                SaveStateForUndo();
            }
        }

        private void TogglePrimary(Guid mediaId, bool value)
        {
            //have only one primary
            foreach (var key in MediaPrimaryValues.Keys.ToList())
                MediaPrimaryValues[key] = key == mediaId && value;

            //update medias
            for (int i = 0; i < Medias.Count; i++)
            {
                var m = Medias[i];
                Medias[i] = m with { IsPrimary = MediaPrimaryValues[m.Id] };
            }

            SaveStateForUndo();
        }

        private async Task RemoveMedia(Guid mediaId)
        {
            if (!ProductId.HasValue) return;

            var removed = await MediaService.RemoveMediaAsync(ProductId.Value, mediaId);
            if (removed)
            {
                Medias.RemoveAll(m => m.Id == mediaId);
                MediaPrimaryValues.Remove(mediaId);
                SaveStateForUndo();
            }
        }

        public async Task<bool> ReorderMediaAsync()
        {
            if (!ProductId.HasValue) return false;
            var req = new ReorderMediaRequest
            {
                ProductId = ProductId.Value,
                OrderedIds = Medias.Select(m => m.Id).ToList()
            };
            return await MediaService.ReorderMediaAsync(ProductId.Value, req);
        }

        //undo /redo
        private void SaveStateForUndo()
        {
            UndoStack.Push(Medias.Select(m => m with { }).ToList());
            RedoStack.Clear();
        }

        private bool CanUndo => UndoStack.Count > 1;
        private bool CanRedo => RedoStack.Count > 0;

        private void Undo()
        {
            if (!CanUndo) return;
            RedoStack.Push(UndoStack.Pop());
            Medias = UndoStack.Peek().Select(m => m with { }).ToList();
            MediaPrimaryValues = Medias.ToDictionary(m => m.Id, m => m.IsPrimary);
        }

        private void Redo()
        {
            if (!CanRedo) return;
            var state = RedoStack.Pop();
            UndoStack.Push(state.Select(m => m with { }).ToList());
            Medias = state.Select(m => m with { }).ToList();
            MediaPrimaryValues = Medias.ToDictionary(m => m.Id, m => m.IsPrimary);
        }
        public List<Guid> GetOrderedIds() => Medias.Select(m => m.Id).ToList();

    }
}
