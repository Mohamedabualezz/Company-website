namespace Invox.Application.Features.Contact.Dtos;

/// <summary>
/// Confirmation response returned to the client upon successful submission of a contact form message.
/// </summary>
public class ContactMessageResponseDto
{
    public Guid Id { get; set; }
    public string Status { get; set; } = "Unread";
    public DateTime CreatedAtUtc { get; set; }
    public string Message { get; set; } = "Your message has been sent successfully. We will get back to you shortly.";
}
