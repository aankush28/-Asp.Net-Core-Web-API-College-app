using AutoMapper;
using DemoNeoGovTest.Data;
using DemoNeoGovTest.Data.Repository;
using DemoNeoGovTest.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace DemoNeoGovTest.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(AuthenticationSchemes ="LoginForLocalUsers" ,Roles = "SuperAdmin,Admin")]
    [Produces("application/json")]
    
    public class StudentController : ControllerBase
    {

        private readonly ILogger<StudentController> _logger;
        private readonly IMapper _mapper;
        private readonly IStudentRepository _studentRepository;
        private APIResponse _apiResponse;

        public StudentController(ILogger<StudentController> logger, IStudentRepository repository, IMapper mapper)
        {
            _logger = logger;
            _studentRepository = repository;
            _mapper = mapper;
            _apiResponse = new APIResponse();
        }
        [HttpGet("All", Name = "GetAllStudents")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        //[AllowAnonymous]
        public async Task<ActionResult<APIResponse>> GetStudents()
        {
            try
            {
                _logger.LogInformation("Getting all students");
                var students = await _studentRepository.GetAllAsync();
                _apiResponse.data = _mapper.Map<List<StudentDTO>>(students);
                _apiResponse.StatusCode = System.Net.HttpStatusCode.OK;
                _apiResponse.Status = true;
                return Ok(_apiResponse);
            }
            catch(Exception ex)
            {
                _apiResponse.Errors.Add(ex.Message);
                _apiResponse.StatusCode = System.Net.HttpStatusCode.InternalServerError;
                _apiResponse.Status = false;
                return _apiResponse;
            }

        }

        [HttpGet("{id:int}", Name = "GetStudentById")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<APIResponse>> GetStudentById(int id)
        {
            if (id <= 0)
            {
                _logger.LogWarning("Invalid student id: {Id}", id);
                return BadRequest();
            }
            try
            {
                var student = await _studentRepository.GetAsync(s => s.Id == id);
                if (student == null)
                {
                    _logger.LogError("Student with id {Id} not found", id);
                    return NotFound($"Student with id {id} not found");
                }

                _apiResponse.data = _mapper.Map<StudentDTO>(student);
                _apiResponse.StatusCode = System.Net.HttpStatusCode.OK;
                _apiResponse.Status = true;
                return Ok(_apiResponse);
            }catch(Exception ex)
            {
                _apiResponse.Errors.Add(ex.Message);
                _apiResponse.StatusCode = System.Net.HttpStatusCode.InternalServerError;
                _apiResponse.Status = false;
                return _apiResponse;
            }
        }

        [HttpGet("{name:alpha}", Name = "GetStudentByName")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<APIResponse>> GetStudentByNameAsync(string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                return BadRequest("Name cannot be null or empty");
            }
            try
            {
                var student = await _studentRepository.GetAsync(s => s.StudentName.ToLower().Contains(name.ToLower()));
                if (student == null)
                {
                    return NotFound($"Student with name {name} not found");
                }

                _apiResponse.data = _mapper.Map<StudentDTO>(student);
                _apiResponse.StatusCode = System.Net.HttpStatusCode.OK;
                _apiResponse.Status = true;
                return Ok(_apiResponse);
            }
            catch(Exception ex)
            {
                _apiResponse.Errors.Add(ex.Message);
                _apiResponse.StatusCode = System.Net.HttpStatusCode.InternalServerError;
                _apiResponse.Status = false;
                return _apiResponse;
            }
        }

        [HttpDelete("{id:int}", Name = "DeleteStudent")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<APIResponse>> DeleteStudent(int id)
        {
            if(id <= 0)
            {
                _logger.LogWarning("Invalid student id: {Id}", id);
                return BadRequest("Id must be greater than zero");
            }
            try
            {
                var exsistingStudent = await _studentRepository.GetAsync(s => s.Id == id, true);
                if (exsistingStudent == null)
                {
                    _logger.LogError("Student with id {Id} not found", id);
                    return NotFound($"Student with id {id} not found");
                }

                await _studentRepository.DeleteAsync(exsistingStudent);
                _apiResponse.StatusCode = System.Net.HttpStatusCode.OK;
                _apiResponse.Status = true;
                _apiResponse.data = true;
                return Ok(_apiResponse);
            }
             catch(Exception ex)
            {
                _apiResponse.Errors.Add(ex.Message);
                _apiResponse.StatusCode = System.Net.HttpStatusCode.InternalServerError;
                _apiResponse.Status = false;
                return _apiResponse;
            }
        }

        [HttpPost]
        [Route("Create")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<APIResponse>> CreateStudent([FromBody] StudentDTO dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            
            if (dto == null)
                return BadRequest("Student data is required");
            try
            {
                var student = _mapper.Map<Student>(dto);
                var studentAfterCreation = await _studentRepository.CreateAsync(student);
                dto.Id = studentAfterCreation.Id;

                _apiResponse.StatusCode = System.Net.HttpStatusCode.Created;
                _apiResponse.Status = true;
                _apiResponse.data = dto;
                return CreatedAtRoute("GetStudentById", new { id = dto.Id }, _apiResponse);
            }
            catch(Exception ex)
            {
                _apiResponse.Errors.Add(ex.Message);
                _apiResponse.StatusCode = System.Net.HttpStatusCode.InternalServerError;
                _apiResponse.Status = false;
                return _apiResponse;
            }
        }

        [HttpPut]
        [Route("Update")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> UpdateStudentAsync([FromBody] StudentDTO dto)
        {
            if (dto == null || dto.Id <= 0)
            {
                return BadRequest("Invalid student data");
            }
            try
            {
                var existingStudent = await _studentRepository.GetAsync(s => s.Id == dto.Id, true);
                if (existingStudent == null)
                {
                    return NotFound($"Student with id {dto.Id} not found");
                }

                var student = _mapper.Map<Student>(dto);
                await _studentRepository.UpdateAsync(student);

                return NoContent();
            }
             catch(Exception ex)
            {

                return BadRequest();
            }
        }

        [HttpPatch]
        [Route("UpdateStudentPartial/{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> UpdateStudentPartial(int id, [FromBody] JsonPatchDocument<StudentDTO> patchDocument)
        {
            if (patchDocument == null || id <= 0)
            {
                return BadRequest("Invalid student data");
            }
            try
            {
                var existingStudent = await _studentRepository.GetAsync(s => s.Id == id, true);
                if (existingStudent == null)
                {
                    return NotFound($"Student with id {id} not found");
                }

                var studentDTO = _mapper.Map<StudentDTO>(existingStudent);
                patchDocument.ApplyTo(studentDTO, ModelState);

                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                existingStudent = _mapper.Map<Student>(studentDTO);
                await _studentRepository.UpdateAsync(existingStudent);

                return NoContent();
            }catch(Exception ex)
            {
                return BadRequest();
            }
        }
    }
}
