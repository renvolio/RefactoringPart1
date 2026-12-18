namespace hellowrld2.DTOS._2block;

public class PaginationDTO
{
    public int Total { get; set; } // кол во мероприятий
    public int Page { get; set; } // номер текущей страницы
    public int PerPage { get; set; } // кол-во объектов на странице
    public int TotalPages // кол-во  страниц
    {
        get { return (int)Math.Ceiling((decimal)Total / PerPage); }
    }
}