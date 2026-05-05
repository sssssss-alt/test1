namespace APBD_TEST_TEMPLATE.DTOs;

public class NotFoundException : Exception
{
    public NotFoundException(string message) : base(message)
    {
    }
}