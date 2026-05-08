using StarterApp.Database.Enums;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StarterApp.Database.Models;

[Table("item_hires")]
[PrimaryKey(nameof(Id))]
public class ItemHire
{
    public int Id {get; set;}
    public int HirerId{get; set;}
    public User? Hirer {get; set;}
    public int ItemId {get; set;}
    public Item? Item {get; set;}
    public DateTime? StartDate {get; set;}
    public DateTime? EndDate {get; set;}
    public DateTime? CreationDate {get; set;} = DateTime.UtcNow;
    public HireStatus Status {get; set;}
}
