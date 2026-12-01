import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import {
  Expense,
  MonthSummary,
  SaveExpenseRequest,
} from '../models/expense.model';

@Injectable({
  providedIn: 'root',
})
export class ExpenseService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = '/api/expenses';

  getExpensesByMonth(year: number, month: number): Observable<Expense[]> {
    return this.http.get<Expense[]>(`${this.baseUrl}/${year}/${month}`);
  }

  createExpense(
    year: number,
    month: number,
    payload: SaveExpenseRequest
  ): Observable<Expense> {
    return this.http.post<Expense>(`${this.baseUrl}/${year}/${month}`, payload);
  }

  updateExpense(id: number, payload: SaveExpenseRequest): Observable<Expense> {
    return this.http.put<Expense>(`${this.baseUrl}/${id}`, payload);
  }

  deleteExpense(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }

  getMonthSummaries(year: number): Observable<MonthSummary[]> {
    return this.http.get<MonthSummary[]>(`${this.baseUrl}/summary/${year}`);
  }
}
