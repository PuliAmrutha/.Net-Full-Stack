using System;

class LoanCalculator
{
    public static void CalculateLoanDetails(
        decimal loanAmount,
        decimal rate,
        int years,
        out decimal totalInterest,
        out decimal totalRepayment,
        out decimal monthlyInstallment)
    {
        totalInterest = (loanAmount * rate * years) / 100;

        totalRepayment = loanAmount + totalInterest;

        monthlyInstallment = totalRepayment / (years * 12);
    }
}