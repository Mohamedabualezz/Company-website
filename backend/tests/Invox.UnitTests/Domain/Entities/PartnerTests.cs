using Invox.Domain.Entities;
using Xunit;

namespace Invox.UnitTests.Domain.Entities;

public class PartnerTests
{
    [Fact]
    public void Constructor_ValidInputs_TrimsAndInitializesDefaults()
    {
        var partner = new Partner(
            name: "  CloudScale Tech  ",
            tagAr: "  شريك تقني  ",
            tagEn: "  Technology Partner  ",
            description: "  Cloud infrastructure collaboration  ",
            logoUrl: "  /uploads/partners/cloudscale.svg  ",
            displayOrder: -3,
            isPublished: true);

        Assert.Equal("CloudScale Tech", partner.Name);
        Assert.Equal("شريك تقني", partner.TagAr);
        Assert.Equal("Technology Partner", partner.TagEn);
        Assert.Equal("Cloud infrastructure collaboration", partner.Description);
        Assert.Equal("/uploads/partners/cloudscale.svg", partner.LogoUrl);
        Assert.Equal(0, partner.DisplayOrder); // Clamped to >= 0
        Assert.True(partner.IsPublished);
        Assert.Null(partner.UpdatedAtUtc);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("A")]
    public void Constructor_InvalidName_ThrowsArgumentException(string invalidName)
    {
        Assert.Throws<ArgumentException>(() => new Partner(invalidName));
    }

    [Fact]
    public void Update_ValidInputs_UpdatesPropertiesAndTimestamp()
    {
        var partner = new Partner("Initial Partner");

        partner.Update(
            name: "Updated Partner",
            tagAr: "شريك استراتيجي",
            tagEn: "Strategic Partner",
            description: "Updated scope",
            logoUrl: null,
            displayOrder: 4,
            isPublished: false);

        Assert.Equal("Updated Partner", partner.Name);
        Assert.Equal("شريك استراتيجي", partner.TagAr);
        Assert.Equal("Strategic Partner", partner.TagEn);
        Assert.Equal("Updated scope", partner.Description);
        Assert.Equal(string.Empty, partner.LogoUrl);
        Assert.Equal(4, partner.DisplayOrder);
        Assert.False(partner.IsPublished);
        Assert.NotNull(partner.UpdatedAtUtc);
    }
}
