using Microsoft.AspNetCore.Authorization;using Microsoft.AspNetCore.Mvc;
namespace CampusCapstone.Controllers;
[Authorize]public class GuideController:Controller{public IActionResult Debugging()=>View();public IActionResult Defense()=>View();public IActionResult Release()=>View();}
