using System.ComponentModel.DataAnnotations;

namespace hellowrld2.DTOS._3block;

public class SongPostDTO
{
    public string Name { get; set; }

    //[RegularExpression(@"^P(([0-9]+Y)?([0-9]+M)?([0-9]+W)?([0-9]+D)?(T([0-9]+H)?([0-9]+M)?([0-9]+(\\.?[0-9]+)?S)?))?$")]
// та, что снизу она проверяет чтбы не было только букв и была хоть число
    [RegularExpression(@"^P(?=.*[0-9])(([0-9]+Y)?([0-9]+M)?([0-9]+W)?([0-9]+D)?(T([0-9]+H)?([0-9]+M)?([0-9]+(\.?[0-9]+)?S)?))?$")]
    public TimeSpan Length { get; set; }

    public Guid AlbumId { get; set; }

    public List<string> SongRatings { get; set; } = new();
    public List<string> StreamingLinks { get; set; } = new();
}