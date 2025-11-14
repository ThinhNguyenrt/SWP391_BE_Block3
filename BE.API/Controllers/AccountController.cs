using BE.Repository.Data.Requests;
using BE.Service.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BE.API.Controllers
{
    [Route("api/accounts")]
    [ApiController]
    [Authorize(Policy = "AdminOnly")]
    public class AccountController : ControllerBase
    {
        private readonly IAccountService _accountService;

        public AccountController(IAccountService service)
        {
            _accountService = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _accountService.GetAllAsync());
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            return Ok(await _accountService.GetByIdAsync(id));
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateUserRequest request)
        {
            return Ok(await _accountService.CreateAsync(request));
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, UpdateUserRequest request)
        {
            return Ok(await _accountService.UpdateAsync(id, request));
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            return Ok(await _accountService.DeleteAsync(id));
        }
    }
}
