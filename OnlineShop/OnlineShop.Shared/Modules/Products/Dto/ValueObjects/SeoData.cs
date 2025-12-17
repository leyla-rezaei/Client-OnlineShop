namespace OnlineShop.Shared.Modules.Products.Dto.ValueObjects
{/// <summary>
 /// Common SEO block used by ProductLocalization, CategoryLocalization, and BrandLocalization.
 /// </summary>
    public sealed record SeoData(
        string? MetaTitle,
        string? MetaDescription,
        string? MetaKeywords,
        string? CanonicalUrl,
        bool RobotsIndex,
        bool RobotsFollow,
        string? OgTitle,
        string? OgDescription,
        string? OgImageUrl,
        string? TwitterCardType)
    {
        public static SeoData Default => new(
            MetaTitle: null,
            MetaDescription: null,
            MetaKeywords: null,
            CanonicalUrl: null,
            RobotsIndex: true,
            RobotsFollow: true,
            OgTitle: null,
            OgDescription: null,
            OgImageUrl: null,
            TwitterCardType: "SummaryLargeImage");
    }
}