using System;
using System.Collections.Generic;
using System.Text;

namespace Zamzam.Seeding.Models;

public class MasteModel
{
    public int MasterId { get; set; }
    public string MasterName { get; set; } = string.Empty;
    public string? CreatedBy { get; set; } = "";
    public DateTime? CreatedDate { get; set; } = DateTime.Now;
    public string? UpdatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedDate { get; set; } = DateTime.Now;

}
