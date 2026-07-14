using FluentValidation;

namespace Streamfy.Application.Features.Wallets.Queries.GetAdminWallet
{
    public class GetAdminWalletQueryValidator : AbstractValidator<GetAdminWalletQuery>
    {
        public GetAdminWalletQueryValidator()
        {
        }
    }
}