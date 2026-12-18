using hellowrld2.DTOS._2block;
using hellowrld2.Models;
using Microsoft.EntityFrameworkCore;

namespace hellowrld2.Services._2block_sort;

public interface IEventService
{
    Task<IEnumerable<EventExtendedDTO>> GetSortedEvents(List<string> sort);
    Task<EventPaginationDTO> GetPaginationEvents(int page, int per_page);

    Task<IEnumerable<EventExtendedDTO>> GetFilteredEvents(string? genre, int? min_price, int? max_price, DateTime? from,
        DateTime? to, string? name);

    Task<EventPaginationDTO> GetSPFEvents(string? genre, string sort, int page, int per_page, DateTime? from,
        DateTime? to);
}

public class EventService : IEventService

{
    private readonly _2SortContext _context;

    public EventService(_2SortContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<EventExtendedDTO>> GetSortedEvents(List<string> sort)
    {
        // создаёи куэрибл запрос, через селект. Помещаем все поля в дто.
        var result = _context.Events.Select(p =>
            new EventExtendedDTO()
            {
                Id = p.Id,
                Name = p.Name,
                Genre = p.Genre.Name,
                Beginning = p.Beginning,
                Venue = p.Venue,
                BasePrice = (float)p.BasePrice,
                AvgRating = p.EventRatings.Any()
                    ? (float)p.EventRatings.Average(r => r.Rating)
                    : 0f
            });

        IOrderedQueryable<EventExtendedDTO> sortedQuery = null;

        // если список sort пуст, то по айди сотрируем
        if (sort.Count == 0)
        {
            sortedQuery = result.OrderBy(e => e.Id);
        }
        else
        {
            foreach (var sortStep in sort)
            {
                var isMinus = sortStep.StartsWith("-");
                string normSortStep = sortStep;
                if (isMinus)
                {
                    normSortStep = sortStep.Substring(1);
                }

                if (sortedQuery == null)
                {
                    switch (normSortStep)
                    {
                        case "price":
                            if (isMinus)
                                sortedQuery = result.OrderByDescending(e => e.BasePrice);
                            else sortedQuery = result.OrderBy(e => e.BasePrice);
                            break;
                        case "beginning":
                            if (isMinus)
                                sortedQuery = result.OrderByDescending(e => e.Beginning);
                            else sortedQuery = result.OrderBy(e => e.Beginning);
                            break;
                        case "avgRating":
                            if (isMinus)
                                sortedQuery = result.OrderByDescending(e => e.AvgRating);
                            else sortedQuery = result.OrderBy(e => e.AvgRating);
                            break;
                    }
                }
                else
                {
                    switch (normSortStep)
                    {
                        case "price":
                            if (isMinus)
                                sortedQuery = sortedQuery.ThenByDescending(e => e.BasePrice);
                            else sortedQuery = sortedQuery.ThenBy(e => e.BasePrice);
                            break;
                        case "beginning":
                            if (isMinus)
                                sortedQuery = sortedQuery.ThenByDescending(e => e.Beginning);
                            else sortedQuery = sortedQuery.ThenBy(e => e.Beginning);
                            break;
                        case "avgRating":
                            if (isMinus)
                                sortedQuery = sortedQuery.ThenByDescending(e => e.AvgRating);
                            else sortedQuery = sortedQuery.ThenBy(e => e.AvgRating);
                            break;
                    }
                }
            }

            sortedQuery = sortedQuery.ThenBy(e => e.Id);
        }


        return await sortedQuery.ToListAsync();
    }

    public async Task<EventPaginationDTO> GetPaginationEvents(int page, int per_page)
    {
        // посчитал сколько эллементов в списке 
        var TotalEvents = await _context.Events.CountAsync();

        //query - переводится как запрос.

        var queryEventsDtos = _context.Events.Select(p =>
            new EventExtendedDTO()
            {
                Id = p.Id,
                Name = p.Name,
                Genre = p.Genre.Name,
                Beginning = p.Beginning,
                Venue = p.Venue,
                BasePrice = (float)p.BasePrice,
                AvgRating = p.EventRatings.Any()
                    ? (float)p.EventRatings.Average(r => r.Rating)
                    : 0f
            });
        // по айди сортируем.
        queryEventsDtos = queryEventsDtos.OrderBy(e => e.Id);

        //
        // if (per_page > TotalEvents)
        // {
        //     per_page = TotalEvents;
        // }

        // создал дто пагинации.
        PaginationDTO paginationDto = new PaginationDTO()
        {
            Page = page,
            PerPage = per_page,
            Total = TotalEvents
        };

        // скип и тэйк  
        var eventsPaginated = queryEventsDtos.Skip((page - 1) * per_page).Take(per_page);


        // сбор итогового дто с  дто-пагинацией
        EventPaginationDTO eventPaginationDto = new EventPaginationDTO()
        {
            PaginationDto = paginationDto,
            EventExtendedDtos = await eventsPaginated.ToListAsync()
        };

        return eventPaginationDto;
    }


    public async Task<IEnumerable<EventExtendedDTO>> GetFilteredEvents(string? genre, int? min_price, int? max_price,
        DateTime? from,
        DateTime? to, string? name)
    {
        var queryEventsDtos = _context.Events.Select(p =>
            new EventExtendedDTO()
            {
                Id = p.Id,
                Name = p.Name,
                Genre = p.Genre.Name,
                Beginning = p.Beginning,
                Venue = p.Venue,
                BasePrice = (float)p.BasePrice,
                AvgRating = p.EventRatings.Any()
                    ? (float)p.EventRatings.Average(r => r.Rating)
                    : 0f
            });

        if (!String.IsNullOrEmpty(genre))
        {
            queryEventsDtos = queryEventsDtos.Where(p => p.Genre == genre);
        }

        if (min_price != null && max_price != null)
        {
            queryEventsDtos = queryEventsDtos.Where(p => p.BasePrice >= min_price && p.BasePrice <= max_price);
        }

        if (from != null && to != null)
        {
            queryEventsDtos = queryEventsDtos.Where(p => p.Beginning >= from && p.Beginning <= to);
        }

        if (!String.IsNullOrEmpty(name))
        {
            queryEventsDtos = queryEventsDtos.Where(p => p.Name.Contains(name));
        }

        queryEventsDtos = queryEventsDtos.OrderBy(p => p.Id);

        return await queryEventsDtos.ToListAsync();
    }

    public async Task<EventPaginationDTO> GetSPFEvents(string? genre, string? sortStep, int page, int per_page,
        DateTime? from,
        DateTime? to)
    {
        var queryEventsDtos = _context.Events.Select(p =>
            new EventExtendedDTO()
            {
                Id = p.Id,
                Name = p.Name,
                Genre = p.Genre.Name,
                Beginning = p.Beginning,
                Venue = p.Venue,
                BasePrice = (float)p.BasePrice,
                AvgRating = p.EventRatings.Any()
                    ? (float)p.EventRatings.Average(r => r.Rating)
                    : 0f
            });

        // фильтрация 1
        if (!String.IsNullOrEmpty(genre))
        {
            queryEventsDtos = queryEventsDtos.Where(p => p.Genre == genre);
        }

        if (from != null && to != null)
        {
            queryEventsDtos = queryEventsDtos.Where(p => p.Beginning >= from && p.Beginning <= to);
        }


        // сортировка 2

        IOrderedQueryable<EventExtendedDTO> sortedQuery = null;
        
        if (String.IsNullOrEmpty(sortStep))
        {
           sortedQuery = queryEventsDtos.OrderBy(e => e.Id);
        }
        else
        {
            //проверка на минус
            var isMinus = sortStep.StartsWith("-");
            string normSortStep = sortStep;

            if (isMinus)
            {
                normSortStep = sortStep.Substring(1);
            }

            switch (normSortStep)
            {
                case "price":
                    if (isMinus)
                        sortedQuery = queryEventsDtos.OrderByDescending(e => e.BasePrice);
                    else sortedQuery = queryEventsDtos.OrderBy(e => e.BasePrice);
                    break;
                case "beginning":
                    if (isMinus)
                        sortedQuery = queryEventsDtos.OrderByDescending(e => e.Beginning);
                    else sortedQuery = queryEventsDtos.OrderBy(e => e.Beginning);
                    break;
                case "avgRating":
                    if (isMinus)
                        sortedQuery = queryEventsDtos.OrderByDescending(e => e.AvgRating);
                    else sortedQuery = queryEventsDtos.OrderBy(e => e.AvgRating);
                    break;
            }
            // по умолчания сортировка по айди
            sortedQuery = sortedQuery.ThenBy(e => e.Id);
        }
       
        
        // пагинация 3
        // посчитал сколько эллементов в списке 
        var totalEvents = await sortedQuery.CountAsync();

        var afterSkipAndTake = sortedQuery.Skip((page - 1) * per_page).Take(per_page);

        var paginationDto = new PaginationDTO()
        {
            Page = page,
            PerPage = per_page,
            Total = totalEvents
        };

        EventPaginationDTO eventPaginationDto = new()
        {
            PaginationDto = paginationDto,
            EventExtendedDtos = await afterSkipAndTake.ToListAsync()
        };
        return eventPaginationDto;
    }
}