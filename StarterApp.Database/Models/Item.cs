using StarterApp.Database.Enums;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StarterApp.Database.Models;

[Table("items")]
public class Item
{
    public int Id {get; set;}
    [Required]
    public string Title {get; set;} = string.Empty;
    [Required]
    public string Description {get; set;} = string.Empty;
    public decimal Dailyrate {get; set;}
    public double Latitude {get; set;}
    public double Longitude {get; set;}
    public int OwnerId {get; set;}
    public User? Owner {get; set;}
    public ItemCategory Category {get; set;}
}