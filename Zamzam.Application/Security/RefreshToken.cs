using System.ComponentModel.DataAnnotations.Schema;
using Zamzam.Domain.V1.Common;

namespace Zamzam.Application.Security;
public class RefreshToken: BaseAuditableEntity
{
    public string UserId { get; set; } = Guid.CreateVersion7().ToString();
    public string Token { get; set; } = Guid.CreateVersion7().ToString();
    public string JwtId { get; set; } = Guid.CreateVersion7().ToString();
    public bool IsUsed { get; set; }
    public bool IsRevoked { get; set; }
    public DateTime AddedDate { get; set; }
    public DateTime ExpiryDate { get; set; }
    public string NewToken { get; set; } = Guid.CreateVersion7().ToString();

    [ForeignKey(nameof(UserId))]
    public ApplicationUser User { get; set; } = new ApplicationUser();
}
