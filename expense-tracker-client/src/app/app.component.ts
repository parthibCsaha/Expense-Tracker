import { CommonModule } from '@angular/common';
import { Component, OnInit, computed, inject, signal } from '@angular/core';
import {
  FormBuilder,
  ReactiveFormsModule,
  Validators,
} from '@angular/forms';
import { Expense, MonthSummary } from './models/expense.model';
import { ExpenseService } from './services/expense.service';

type SortField = 'date-desc' | 'date-asc' | 'amount-desc' | 'amount-asc';

const SHORT_MONTHS = [
  'Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun',
  'Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec',
];

const FULL_MONTHS = [
  'January', 'February', 'March', 'April', 'May', 'June',
  'July', 'August', 'September', 'October', 'November', 'December',
];

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './app.component.html',
  styleUrl: './app.component.css',
})
export class AppComponent implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly expenseService = inject(ExpenseService);

  private readonly now = new Date();

  readonly selectedYear = signal<number>(this.now.getFullYear());
  readonly selectedMonth = signal<number>(this.now.getMonth() + 1);
  readonly expenses = signal<Expense[]>([]);
  readonly monthSummaries = signal<MonthSummary[]>([]);
  readonly loadingExpenses = signal<boolean>(false);
  readonly loadingSummaries = signal<boolean>(false);
  readonly saving = signal<boolean>(false);
  readonly errorMessage = signal<string | null>(null);
  readonly editingExpenseId = signal<number | null>(null);
  readonly pendingDeleteId = signal<number | null>(null);
  readonly searchQuery = signal<string>('');
  readonly sortBy = signal<SortField>('date-desc');

  readonly shortMonths = SHORT_MONTHS;

  readonly expenseForm = this.fb.nonNullable.group({
    subject: ['', [Validators.required, Validators.maxLength(200)]],
    amount: [null as unknown as number, [Validators.required, Validators.min(0.01)]],
    date: [this.getDefaultDateForMonth(this.now.getFullYear(), this.now.getMonth() + 1), [Validators.required]],
  });

  readonly selectedMonthName = computed(
    () => FULL_MONTHS[this.selectedMonth() - 1]
  );

  readonly minDateForSelectedMonth = computed(() =>
    this.formatIsoDate(this.selectedYear(), this.selectedMonth(), 1)
  );

  readonly maxDateForSelectedMonth = computed(() => {
    const lastDay = new Date(this.selectedYear(), this.selectedMonth(), 0).getDate();
    return this.formatIsoDate(this.selectedYear(), this.selectedMonth(), lastDay);
  });

  readonly filteredExpenses = computed(() => {
    const query = this.searchQuery().trim().toLowerCase();
    const sort = this.sortBy();

    const filtered = this.expenses().filter((item) =>
      query ? item.subject.toLowerCase().includes(query) : true
    );

    return [...filtered].sort((a, b) => {
      switch (sort) {
        case 'date-asc':
          return a.date.localeCompare(b.date) || a.id - b.id;
        case 'amount-desc':
          return b.amount - a.amount;
        case 'amount-asc':
          return a.amount - b.amount;
        case 'date-desc':
        default:
          return b.date.localeCompare(a.date) || b.id - a.id;
      }
    });
  });

  readonly selectedMonthTotal = computed(() =>
    this.expenses().reduce((sum, item) => sum + item.amount, 0)
  );

  readonly selectedMonthAverage = computed(() => {
    const list = this.expenses();
    return list.length ? this.selectedMonthTotal() / list.length : 0;
  });

  readonly highestExpense = computed(() => {
    const list = this.expenses();
    return list.length ? Math.max(...list.map((e) => e.amount)) : 0;
  });

  readonly yearlyTotal = computed(() =>
    this.monthSummaries().reduce((sum, m) => sum + m.totalExpense, 0)
  );

  ngOnInit(): void {
    this.loadYearSummaries();
    this.loadMonthExpenses();
  }

  selectMonth(month: number): void {
    if (this.selectedMonth() === month) return;
    this.selectedMonth.set(month);
    this.cancelEdit();
    this.pendingDeleteId.set(null);
    this.loadMonthExpenses();
  }

  changeYear(delta: number): void {
    const nextYear = this.selectedYear() + delta;
    if (nextYear < 1900 || nextYear > 2100) return;
    this.selectedYear.set(nextYear);
    this.cancelEdit();
    this.pendingDeleteId.set(null);
    this.loadYearSummaries();
    this.loadMonthExpenses();
  }

  getSummaryForMonth(month: number): MonthSummary | undefined {
    return this.monthSummaries().find((m) => m.month === month);
  }

  onSubmit(): void {
    if (this.expenseForm.invalid) {
      this.expenseForm.markAllAsTouched();
      return;
    }

    const raw = this.expenseForm.getRawValue();
    const payload = {
      subject: raw.subject.trim(),
      amount: Number(raw.amount),
      date: raw.date,
    };

    if (!payload.subject || payload.amount <= 0) {
      return;
    }

    this.saving.set(true);
    this.errorMessage.set(null);

    const editingId = this.editingExpenseId();

    if (editingId !== null) {
      this.expenseService.updateExpense(editingId, payload).subscribe({
        next: (updated) => {
          this.saving.set(false);
          this.cancelEdit();
          // If the user moved the date to another month/year, jump or refresh cleanly
          if (
            updated.year !== this.selectedYear() ||
            updated.month !== this.selectedMonth()
          ) {
            this.selectedYear.set(updated.year);
            this.selectedMonth.set(updated.month);
          }
          this.loadMonthExpenses();
          this.loadYearSummaries();
        },
        error: (err) => {
          this.saving.set(false);
          this.errorMessage.set(this.extractError(err, 'Failed to update expense.'));
        },
      });
    } else {
      this.expenseService
        .createExpense(this.selectedYear(), this.selectedMonth(), payload)
        .subscribe({
          next: () => {
            this.saving.set(false);
            this.resetFormToSelectedMonth();
            this.loadMonthExpenses();
            this.loadYearSummaries();
          },
          error: (err) => {
            this.saving.set(false);
            this.errorMessage.set(this.extractError(err, 'Failed to add expense.'));
          },
        });
    }
  }

  startEdit(expense: Expense): void {
    this.editingExpenseId.set(expense.id);
    this.pendingDeleteId.set(null);
    this.expenseForm.setValue({
      subject: expense.subject,
      amount: expense.amount,
      date: expense.date.slice(0, 10),
    });
  }

  cancelEdit(): void {
    this.editingExpenseId.set(null);
    this.resetFormToSelectedMonth();
  }

  requestDelete(id: number): void {
    this.pendingDeleteId.set(id);
  }

  cancelDelete(): void {
    this.pendingDeleteId.set(null);
  }

  confirmDelete(id: number): void {
    this.errorMessage.set(null);
    this.expenseService.deleteExpense(id).subscribe({
      next: () => {
        this.pendingDeleteId.set(null);
        if (this.editingExpenseId() === id) {
          this.cancelEdit();
        }
        this.loadMonthExpenses();
        this.loadYearSummaries();
      },
      error: (err) => {
        this.errorMessage.set(this.extractError(err, 'Failed to delete expense.'));
      },
    });
  }

  onSearchInput(event: Event): void {
    const value = (event.target as HTMLInputElement).value;
    this.searchQuery.set(value);
  }

  onSortChange(event: Event): void {
    const value = (event.target as HTMLSelectElement).value as SortField;
    this.sortBy.set(value);
  }

  formatDisplayDate(isoDate: string): string {
    const datePart = isoDate.slice(0, 10);
    const [y, m, d] = datePart.split('-').map(Number);
    if (!y || !m || !d) return isoDate;
    return `${SHORT_MONTHS[m - 1]} ${String(d).padStart(2, '0')}, ${y}`;
  }

  private loadMonthExpenses(): void {
    this.loadingExpenses.set(true);
    this.errorMessage.set(null);
    this.expenseService
      .getExpensesByMonth(this.selectedYear(), this.selectedMonth())
      .subscribe({
        next: (data) => {
          this.expenses.set(data);
          this.loadingExpenses.set(false);
        },
        error: (err) => {
          this.loadingExpenses.set(false);
          this.errorMessage.set(
            this.extractError(err, 'Could not load expenses. Make sure the API is running.')
          );
        },
      });
  }

  private loadYearSummaries(): void {
    this.loadingSummaries.set(true);
    this.expenseService.getMonthSummaries(this.selectedYear()).subscribe({
      next: (data) => {
        this.monthSummaries.set(data);
        this.loadingSummaries.set(false);
      },
      error: () => {
        this.loadingSummaries.set(false);
      },
    });
  }

  private resetFormToSelectedMonth(): void {
    this.expenseForm.reset({
      subject: '',
      amount: null as unknown as number,
      date: this.getDefaultDateForMonth(
        this.selectedYear(),
        this.selectedMonth()
      ),
    });
  }

  private getDefaultDateForMonth(year: number, month: number): string {
    const isCurrentMonth =
      year === this.now.getFullYear() && month === this.now.getMonth() + 1;
    const day = isCurrentMonth ? this.now.getDate() : 1;
    return this.formatIsoDate(year, month, day);
  }

  private formatIsoDate(year: number, month: number, day: number): string {
    return `${year}-${String(month).padStart(2, '0')}-${String(day).padStart(2, '0')}`;
  }

  private extractError(err: unknown, fallback: string): string {
    if (
      typeof err === 'object' &&
      err !== null &&
      'error' in err &&
      typeof (err as { error?: { detail?: string; title?: string } }).error === 'object'
    ) {
      const apiErr = (err as { error?: { detail?: string; title?: string } }).error;
      if (apiErr?.detail) return apiErr.detail;
      if (apiErr?.title) return apiErr.title;
    }
    return fallback;
  }
}
