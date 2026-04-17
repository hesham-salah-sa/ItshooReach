using Microsoft.AspNetCore.Identity;
using System;

namespace ItshooReach.Application.Domain.IdentityEntities
{
 public class ApplicationUser : IdentityUser<Guid>
 {
  public string? PersonName { get; set; }
 }
}
