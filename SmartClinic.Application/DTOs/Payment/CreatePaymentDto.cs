namespace SmartClinic.Application.DTOs.Payment
{
    public class CreatePaymentDto
    {
        public decimal Amount { get; set; }
        public DateTime PaymentDate { get; set; }
        public int AppointmentId { get; set; }
    }
}