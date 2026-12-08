using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

public class LoginRequest
{
    public string Username { get; set; }
    public string Password { get; set; }
}