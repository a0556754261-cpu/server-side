using Microsoft.AspNetCore.Mvc;

namespace SERVER.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ContactsController : Controller
    {
        [HttpGet]
        public ActionResult<List<Contact>> Get()
        {
            return Ok(ContactsData.Contacts);
        }
        [HttpGet("{id}")]
        public ActionResult<Contact> GetById(int id)
        {
            Contact contact = ContactsData.Contacts.FirstOrDefault(c => c.Id == id);

            if (contact == null)
            {
                return NotFound();
            }

            return Ok(contact);
        }
        [HttpPost]
        public ActionResult<Contact> Create([FromBody] Contact contact)
        {
            if (contact.Email == null || contact.FirstName == null)
            {
                return BadRequest();
            }
            // מזהה ייחודי חדש לכל איש קשר
            contact.Id = ContactsData.Contacts.Count == 0 ? 1 : ContactsData.Contacts.Max(c => c.Id) + 1;
            ContactsData.Contacts.Add(contact);
            return CreatedAtAction(nameof(GetById), new { id = contact.Id }, contact);
        }
        [HttpPut("{id}")]
        public ActionResult<Contact> PutById(int id, Contact contact)
        {
            Contact existingContact = ContactsData.Contacts.FirstOrDefault(c => c.Id == id);
            if (existingContact == null)
            {
                return NotFound();
            }
            existingContact.Status = contact.Status;
            existingContact.Email = contact.Email;
            existingContact.Phone = contact.Phone;
            existingContact.FirstName = contact.FirstName;
            existingContact.LastName = contact.LastName;

            return Ok(existingContact);
        }

        [HttpDelete("{id}")]
        public ActionResult<Contact> DeleteById(int id)
        {
            Contact existingContact = ContactsData.Contacts.FirstOrDefault(c => c.Id == id);
            if (existingContact == null)
            {
                return NotFound();
            }
            ContactsData.Contacts.Remove(existingContact);
            return Ok("Delete success");
        }

    }
}
