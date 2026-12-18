// using hellowrld2.DTOS._3block;
// using hellowrld2.Services._3block_validation;
// using Microsoft.AspNetCore.Mvc;
//
// namespace hellowrld2.Controllers._3block_validation_controllers;
//
// [ApiController]
// [Route("api/[controller]")]
// public class AlbumController : ControllerBase
// {
//     private readonly IAlbumService _albumService;
//
//     public AlbumController(IAlbumService albumService)
//     {
//         _albumService = albumService;
//     }
//
//     [HttpGet]
//     public async Task<ActionResult<IEnumerable<AlbumGetDTO>>> AlbumGetDto()
//     {
//         return Ok(await _albumService.GetAlbums());
//     }
//
//     [HttpPost]
//     public async Task<ActionResult> AlbumPost()
//     {
//         
//     }
// }