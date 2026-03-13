using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Managing.Models
{
    public class LoginRequest
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }
}