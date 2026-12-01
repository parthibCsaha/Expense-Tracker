export interface Expense {
  id: number;
  subject: string;
  amount: number;
  date: string;
  month: number;
  year: number;
}

export interface SaveExpenseRequest {
  subject: string;
  amount: number;
  date: string;
}

export interface MonthSummary {
  month: number;
  year: number;
  monthName: string;
  totalExpense: number;
  expenseCount: number;
}
