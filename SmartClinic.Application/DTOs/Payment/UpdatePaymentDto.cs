namespace SmartClinic.Application.DTOs.Payment
{
    public class UpdatePaymentDto
    {
        public decimal Amount { get; set; }
        public DateTime PaymentDate { get; set; }
    }
}