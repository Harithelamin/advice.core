using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using advice.core.DAL;
using advice.core.Models;

namespace advice.core.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ContactUsController : ControllerBase
    {
        private readonly ILogger<ContactUsController> _logger;
        private readonly IFileService _fileService;
        private readonly IContactUsRepository _contactUsRepo;
        private readonly IEmailSender _emailSender;

        public ContactUsController(
            ILogger<ContactUsController> logger,
            IFileService fileService,
            IContactUsRepository contactUsRepo,
            IEmailSender emailSender)
        {
            _logger = logger;
            _fileService = fileService;
            _contactUsRepo = contactUsRepo;
            _emailSender = emailSender;
        }

        // GET api/contactus
        [HttpGet]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> GetMessages()
        {
            List<ContactUsMessage> messages = await _contactUsRepo.GetAllAsync();
            return Ok(messages);
        }

        // GET api/contactus/{id}
        [HttpGet("{id}")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> GetMessage(int id)
        {
            var message = await _contactUsRepo.GetByIdAsync(id);
            if (message == null) return NotFound();

            return Ok(message);
        }


        // POST api/contactus
        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> SubmitContactForm([FromForm] ContactUsDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var savedFilePaths = new List<string>();

            if (dto.Files != null)
            {
                foreach (var file in dto.Files)
                {
                    var path = await _fileService.SaveAsync(file, "contactus");
                    savedFilePaths.Add(path);
                }
            }

            var messageEntity = new ContactUsMessage
            {
                Name = dto.Name,
                Email = dto.Email,
                Mobile = dto.Mobile,
                Message = dto.Message,
                FilePaths = savedFilePaths,
                AdminReply = null
            };

            await _contactUsRepo.AddAsync(messageEntity);
            await _contactUsRepo.SaveChangesAsync();

            _logger.LogInformation("Contact form submitted by {Name} with {Count} files.", dto.Name, savedFilePaths.Count);

            return Ok(new { message = "Contact form submitted successfully." });
        }

        // PUT api/contactus/{id} - Admin reply to message
        [HttpPut("{id}")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> ReplyToMessage(int id, [FromBody] ReplyDto dto)
        {
            try
            {
                var message = await _contactUsRepo.GetByIdAsync(id);
                if (message == null)
                    return NotFound();

                message.AdminReply = dto.AdminReply?.Trim();
                await _contactUsRepo.SaveChangesAsync();

                // Sending Email
                if (!string.IsNullOrEmpty(message.Email))
                {
                    string subject = "Reply to your message";
                    string body = $@"
                <p>Dear user,</p>
                <p>Here is the reply to your message:</p>
                <blockquote>{System.Net.WebUtility.HtmlEncode(message.AdminReply)}</blockquote>
                <p>Best regards,<br/>Islam Advice</p>";

                    await _emailSender.SendEmailAsync(message.Email, subject, body);
                }

                return Ok(message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error replying to message with id {MessageId}", id);
                return StatusCode(500, "Internal server error while replying to message");
            }
        }


        // DELETE api/contactus/{id}
        [HttpDelete("{id}")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> DeleteMessage(int id)
        {
            var message = await _contactUsRepo.GetByIdAsync(id);
            if (message == null) return NotFound();

            _contactUsRepo.Remove(message);
            await _contactUsRepo.SaveChangesAsync();

            return Ok();
        }
    }
}
