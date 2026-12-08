using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

public class RatingDto
{
    public int Score { get; set; }
    public string Comment { get; set; }
}
