using Microsoft.AspNetCore.Mvc;
using BankApiDotnet.Data;
using Microsoft.EntityFrameworkCore;
using BankApiDotnet.Models;
using BankApiDotnet.DTOs;
using BankApiDotnet.Services;

namespace BankApiDotnet.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly JwtService _jwtService;

    public UsersController(AppDbContext context, JwtService jwtService)
    {
        _context = context;
        _jwtService = jwtService;
    }

    [HttpPost("register")]
    public async Task<ActionResult<UserResponseDTO>> Register(RegisterDTO dto)
    {
        var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);
        if (existingUser != null)
            return BadRequest("El email ya está registrado");

        var user = new User
        {
            Nombre = dto.Nombre,
            Email = dto.Email,
            HashedPassword = BCrypt.Net.BCrypt.HashPassword(dto.Password)
        };
        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        return Ok(new UserResponseDTO
        {
            Id = user.Id,
            Nombre = user.Nombre,
            Email = user.Email,
            Activo = user.Activo,
            CreadoEn = user.CreadoEn
        });
    }

    [HttpPost("login")]
    public async Task<ActionResult> Login(LoginDTO dto)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);
        if (user == null)
            return Unauthorized("Credenciales incorrectas");

        if (!BCrypt.Net.BCrypt.Verify(dto.Password, user.HashedPassword))
            return Unauthorized("Credenciales incorrectas");

        var token = _jwtService.GenerarToken(user);
        return Ok(new { access_token = token, token_type = "bearer" });
    }
}