using MediatR;

namespace AmirFix.Application.Features.FinancialTransactions.GetProfitLoss;

public sealed record ProfitLossReportDto(DateTime? FromDate, DateTime? ToDate, decimal SalesRevenue, decimal OtherIncome, decimal OperatingExpenses, decimal OperatingResultBeforeCostOfGoods, int ConfirmedSalesInvoiceCount, bool CostOfGoodsIncluded, string Note);
public sealed record GetProfitLossQuery(DateTime? FromDate = null, DateTime? ToDate = null) : IRequest<ProfitLossReportDto>;
