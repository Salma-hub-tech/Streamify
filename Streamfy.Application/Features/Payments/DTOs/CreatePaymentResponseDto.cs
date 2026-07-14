using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Streamfy.Application.Features.Payments.DTOs
{
    public record CreatePaymentResponseDto(
    string PaymentUrl,
    string TransactionId
);
}
