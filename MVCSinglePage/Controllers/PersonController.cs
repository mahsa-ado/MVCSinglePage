
using MVCSinglePage.ApplicationServices.Dtos.PersonDtos;
using MVCSinglePage.ApplicationServices.Services.Contracts;
using MVCSinglePage.Models;
using MVCSinglePage.Models.DomainModels.PersonAggregates;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

public class PersonController : Controller
{

    private readonly IPersonApplicationService _personApplicationService;

    #region [-ctor-]
    public PersonController(IPersonApplicationService personApplicationService)
    {
        _personApplicationService = personApplicationService;

    }
    #endregion

    #region [- GetDetails() -]
    [HttpGet]
    public async Task<IActionResult> GetDetails([FromQuery] GetPersonByIdDto getPersonByIdDto)
    {
        var result = await _personApplicationService.GetPersonDetail(getPersonByIdDto);
        if (result == null)
        {
            return BadRequest(new{ message = "The submitted information could not be processed."});
        }
        else
        {
            return Json(result);
        }
    }
    #endregion

    #region [- Put() -]
    [HttpPost]
    public async Task<IActionResult> Put([FromBody] PutPersonDto putPersonDto)
    {
        if (ModelState.IsValid)
        {
            await _personApplicationService.Put(putPersonDto);
            return Json(new { success = true, message = "Operation successful" });
        }
        else
        {
            return Json(new { success = false, message = "Operation failed" });
        }
    }
    #endregion
    
    #region [- Delete() -]
    [HttpPost]
    public async Task<IActionResult> Delete([FromBody]DeletePersonDto deletePersonDto)
    {
        if (deletePersonDto == null || deletePersonDto.Id == Guid.Empty)
        {
            return BadRequest(new { success = false, message = "Invalid person id" });
        }
        if (ModelState.IsValid)
        {

            await _personApplicationService.Delete(deletePersonDto);
            return Json(new { success = true, message = "Person deleted successfully" });

        }
        else
        {
            return BadRequest(new { success = false, message = "Validation failed" });
        }
    }
    #endregion

    #region [- Get() -]
    public async Task<IActionResult> Get()
    {
        var result = await _personApplicationService.GetAllPerson();
        return Json(result);
    }
    #endregion

    #region [- Post() -]
    [HttpPost]
    public async Task<IActionResult> Post([FromBody] PostPersonDto postPersonDto)

    {
        if (ModelState.IsValid)
        {
            await _personApplicationService.Post(postPersonDto);
            return Json(new { success = true, message = "Operation successful" });
        }
        else
        {
            return Json(new { success = false, message = "Validation failed" });
        }

    }
    #endregion

    
}
