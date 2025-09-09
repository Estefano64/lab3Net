using Microsoft.AspNetCore.Mvc;
using Lab3UlisesSoto.Repositories;
using Lab3UlisesSoto.Models;
using Lab3UlisesSoto.DTOs;

namespace Lab3UlisesSoto.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class UsersController : ControllerBase
    {
        private readonly IUserRepository _userRepository;

        public UsersController(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        /// <summary>
        /// Obtiene todos los usuarios activos con sus roles
        /// </summary>
        /// <returns>Lista de usuarios</returns>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<UserResponseDto>), 200)]
        public async Task<ActionResult<IEnumerable<UserResponseDto>>> GetUsers()
        {
            var users = await _userRepository.GetUsersWithRolesAsync();
            
            var userDtos = users.Select(u => new UserResponseDto
            {
                Id = u.Id,
                Nombre = u.Nombre,
                Apellido = u.Apellido,
                Email = u.Email,
                CodigoEstudiante = u.CodigoEstudiante,
                RolNombre = u.Role?.Nombre ?? "Sin rol",
                Empresa = u.Empresa,
                Universidad = u.Universidad,
                Activo = u.Activo ?? true
            });

            return Ok(userDtos);
        }

        /// <summary>
        /// Obtiene un usuario por ID
        /// </summary>
        /// <param name="id">ID del usuario</param>
        /// <returns>Datos del usuario</returns>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(UserResponseDto), 200)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<UserResponseDto>> GetUser(int id)
        {
            var user = await _userRepository.GetUserWithRoleByIdAsync(id);
            
            if (user == null)
                return NotFound($"Usuario con ID {id} no encontrado");

            var userDto = new UserResponseDto
            {
                Id = user.Id,
                Nombre = user.Nombre,
                Apellido = user.Apellido,
                Email = user.Email,
                CodigoEstudiante = user.CodigoEstudiante,
                RolNombre = user.Role?.Nombre ?? "Sin rol",
                Empresa = user.Empresa,
                Universidad = user.Universidad,
                Activo = user.Activo ?? true
            };

            return Ok(userDto);
        }

        /// <summary>
        /// Crea un nuevo usuario
        /// </summary>
        /// <param name="userDto">Datos del usuario a crear</param>
        /// <returns>Usuario creado</returns>
        [HttpPost]
        [ProducesResponseType(typeof(UserResponseDto), 201)]
        [ProducesResponseType(400)]
        public async Task<ActionResult<UserResponseDto>> CreateUser(UserCreateDto userDto)
        {
            try
            {
                // Validar email único
                if (await _userRepository.EmailExistsAsync(userDto.Email))
                {
                    return BadRequest("El email ya existe en el sistema");
                }

                var user = new User
                {
                    Nombre = userDto.Nombre,
                    Apellido = userDto.Apellido,
                    Email = userDto.Email,
                    Password = userDto.Password, // En producción: hashear
                    CodigoEstudiante = userDto.CodigoEstudiante,
                    RoleId = userDto.RoleId,
                    Empresa = userDto.Empresa,
                    Universidad = userDto.Universidad,
                    Activo = true
                };

                await _userRepository.AddAsync(user);
                
                if (!await _userRepository.SaveChangesAsync())
                {
                    return BadRequest("No se pudo crear el usuario");
                }

                // Recargar el usuario con el rol incluido
                user = await _userRepository.GetUserWithRoleByIdAsync(user.Id) ?? user;

                var responseDto = new UserResponseDto
                {
                    Id = user.Id,
                    Nombre = user.Nombre,
                    Apellido = user.Apellido,
                    Email = user.Email,
                    CodigoEstudiante = user.CodigoEstudiante,
                    RolNombre = user.Role?.Nombre ?? "Sin rol",
                    Empresa = user.Empresa,
                    Universidad = user.Universidad,
                    Activo = user.Activo ?? true
                };

                return CreatedAtAction(nameof(GetUser), new { id = user.Id }, responseDto);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error al crear usuario: {ex.Message}");
            }
        }

        /// <summary>
        /// Actualiza un usuario existente
        /// </summary>
        /// <param name="id">ID del usuario</param>
        /// <param name="userDto">Datos actualizados</param>
        /// <returns>Usuario actualizado</returns>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(UserResponseDto), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<UserResponseDto>> UpdateUser(int id, UserCreateDto userDto)
        {
            try
            {
                var user = await _userRepository.GetByIdAsync(id);
                if (user == null)
                    return NotFound($"Usuario con ID {id} no encontrado");

                // Validar email único (excluyendo el usuario actual)
                var existingUser = await _userRepository.GetUserByEmailAsync(userDto.Email);
                if (existingUser != null && existingUser.Id != id)
                {
                    return BadRequest("El email ya existe en el sistema");
                }

                user.Nombre = userDto.Nombre;
                user.Apellido = userDto.Apellido;
                user.Email = userDto.Email;
                user.CodigoEstudiante = userDto.CodigoEstudiante;
                user.RoleId = userDto.RoleId;
                user.Empresa = userDto.Empresa;
                user.Universidad = userDto.Universidad;

                _userRepository.Update(user);
                
                if (!await _userRepository.SaveChangesAsync())
                {
                    return BadRequest("No se pudo actualizar el usuario");
                }

                // Recargar el usuario con el rol incluido
                user = await _userRepository.GetUserWithRoleByIdAsync(user.Id) ?? user;

                var responseDto = new UserResponseDto
                {
                    Id = user.Id,
                    Nombre = user.Nombre,
                    Apellido = user.Apellido,
                    Email = user.Email,
                    CodigoEstudiante = user.CodigoEstudiante,
                    RolNombre = user.Role?.Nombre ?? "Sin rol",
                    Empresa = user.Empresa,
                    Universidad = user.Universidad,
                    Activo = user.Activo ?? true
                };

                return Ok(responseDto);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error al actualizar usuario: {ex.Message}");
            }
        }

        /// <summary>
        /// Elimina (desactiva) un usuario
        /// </summary>
        /// <param name="id">ID del usuario</param>
        /// <returns>Confirmación de eliminación</returns>
        [HttpDelete("{id}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
                return NotFound($"Usuario con ID {id} no encontrado");

            // Desactivar en lugar de eliminar (soft delete)
            user.Activo = false;
            _userRepository.Update(user);
            
            if (!await _userRepository.SaveChangesAsync())
            {
                return BadRequest("No se pudo eliminar el usuario");
            }

            return NoContent();
        }

        /// <summary>
        /// Obtiene usuarios por rol
        /// </summary>
        /// <param name="roleId">ID del rol</param>
        /// <returns>Lista de usuarios del rol especificado</returns>
        [HttpGet("by-role/{roleId}")]
        [ProducesResponseType(typeof(IEnumerable<UserResponseDto>), 200)]
        public async Task<ActionResult<IEnumerable<UserResponseDto>>> GetUsersByRole(int roleId)
        {
            var users = await _userRepository.GetUsersByRoleAsync(roleId);
            
            var userDtos = users.Select(u => new UserResponseDto
            {
                Id = u.Id,
                Nombre = u.Nombre,
                Apellido = u.Apellido,
                Email = u.Email,
                CodigoEstudiante = u.CodigoEstudiante,
                RolNombre = u.Role?.Nombre ?? "Sin rol",
                Empresa = u.Empresa,
                Universidad = u.Universidad,
                Activo = u.Activo ?? true
            });

            return Ok(userDtos);
        }
    }
}