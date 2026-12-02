using MediatR;

namespace AmirFix.Application.Features.FinancialTransactions.GetProfitLoss;

public sealed record ProfitLossReportDto(DateTime? FromDate, DateTime? ToDate, decimal SalesRevenue, decimal CostOfGoodsSold, decimal GrossProfit, decimal OtherIncome, decimal OperatingExpenses, decimal OperatingResult, int ConfirmedSalesInvoiceCount, int UncostedSalesItemCount, bool CostOfGoodsIncluded, string Note);
public sealed record GetProfitLossQuery(DateTime? FromDate = null, DateTime? ToDate = null) : IRequest<ProfitLossReportDto>;
