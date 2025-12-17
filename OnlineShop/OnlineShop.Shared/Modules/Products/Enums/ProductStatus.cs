namespace OnlineShop.Shared.Modules.Products.Enums
{
    public enum ProductStatus
    {
        Draft = 0,         // created but not ready
        InReview = 1,      // waiting for admin / content approval
        Rejected = 2,      // reviewed and rejected (store reason in separate table/field)
        Published = 3,     // shown to public (if IsVisible == true)
        Unpublished = 4,   // was published before, now taken down
        Private = 5,       // private for some user only
        Archived = 6       // old, not for sale, kept for history
    }
}
