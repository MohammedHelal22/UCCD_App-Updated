using System.ComponentModel.DataAnnotations.Schema;

namespace UCCD_App.Models;

public class UserProfileDetails : BaseEntity
{
    public string UserId { get; set; } = "";
    public string Education { get; set; } = "";
    public string Skills { get; set; } = "";
    public string Interests { get; set; } = "";
    public string CareerGoal { get; set; } = "";

    [ForeignKey(nameof(UserId))]
    public ApplicationUser? User { get; set; }
}
