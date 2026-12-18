namespace hellowrld2.DTOS._2block;

public class EventPaginationDTO
{
    public PaginationDTO PaginationDto { get; set; }
    public List<EventExtendedDTO> EventExtendedDtos { get; set; } = new List<EventExtendedDTO>();
    
}