using Microsoft.AspNetCore.Mvc;
using WebApiWithSwagger.Exceptions;
using WebApiWithSwagger.Models;
using WebApiWithSwagger.Services;

[ApiController]
[Route("api/[controller]")]
public class CustomersController : ControllerBase
{
    private readonly ICustomerService _customerService;

    public CustomersController(ICustomerService customerService)
    {
        _customerService = customerService;
    }

    [HttpGet]
    public ActionResult<List<Customer>> GetActiveCustomers()
    {
        return _customerService.GetActiveCustomers();
    }

    [HttpGet("{id}")]
    public ActionResult<Customer> GetById(int id)
    {
        try
        {
            return _customerService.GetById(id);
        }
        catch (CustomerNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }

    [HttpPost]
    public ActionResult<Customer> Create([FromBody] CreateCustomerRequest request)
    {
        try
        {
            var customer = _customerService.Create(request.Name, request.Email);
            return CreatedAtAction(nameof(GetById), new { id = customer.Id }, customer);
        }
        catch (DuplicateEmailException ex)
        {
            return Conflict(ex.Message);
        }
    }

    [HttpPost("{id}/deactivate")]
    public IActionResult Deactivate(int id)
    {
        try
        {
            _customerService.Deactivate(id);
            return NoContent();
        }
        catch (CustomerNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (CustomerAlreadyInactiveException ex)
        {
            return BadRequest(ex.Message);
        }
    }
    [HttpPost("{id}/activate")]
    public IActionResult Activate(int id)
    {
        try
        {
            _customerService.Activate(id);
            return NoContent();
        }
        catch (CustomerNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (CustomerAlreadyActiveException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}

public class CreateCustomerRequest
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}
