using System.ComponentModel.DataAnnotations;
namespace CampusCapstone.Models;
public class Student { public int Id{get;set;} [Required, StringLength(120)] public string FullName{get;set;}=""; [Required,EmailAddress,StringLength(160)] public string Email{get;set;}=""; [Required,StringLength(100)] public string Specialty{get;set;}=""; [Range(1,6)] public int Course{get;set;}=1; [Phone,StringLength(30)] public string? Phone{get;set;} public string? Image{get;set;} public DateTime CreatedAt{get;set;}=DateTime.UtcNow; }
public class TestRun { public int Id{get;set;} public string TestId{get;set;}=""; public string Title{get;set;}=""; public string Status{get;set;}="PASS"; public string Expected{get;set;}=""; public string Actual{get;set;}=""; public DateTime RunAt{get;set;}=DateTime.UtcNow; }
public class Activity { public int Id{get;set;} public string Message{get;set;}=""; public DateTime At{get;set;}=DateTime.UtcNow; }
