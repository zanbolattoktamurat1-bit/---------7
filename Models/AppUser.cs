using Microsoft.AspNetCore.Identity;
namespace CampusCapstone.Models;
public class AppUser:IdentityUser { public string DisplayName {get;set;}=""; }
