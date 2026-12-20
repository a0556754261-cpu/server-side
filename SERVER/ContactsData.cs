namespace SERVER
{
    public class ContactsData
    {
        public static List<Contact> Contacts = new List<Contact>
        {
            new Contact("שרה", "כהן", "0501234567", "sara@gmail.com") { Id = 1 },
            new Contact("רחל", "לוי", "0521234567", "rachel@gmail.com") { Id = 2 },
            new Contact("דבורה", "מזרחי", "0541234567", "devora@gmail.com") { Id = 3 },
            new Contact("לאה", "פרידמן", "0581234567", "lea@gmail.com") { Id = 4 }
        };
    }
}
