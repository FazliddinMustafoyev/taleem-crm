import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { DashboardStats, Expense, TeacherAdvance } from '../models/finance.model';

@Injectable({
    providedIn: 'root'
})
export class FinanceService {
    private apiUrl = `${environment.apiUrl}/Finance`;

    constructor(private http: HttpClient) { }

    getStats(month: number, year: number): Observable<DashboardStats> {
        return this.http.get<DashboardStats>(`${this.apiUrl}/stats?month=${month}&year=${year}`);
    }

    getExpenses(): Observable<Expense[]> {
        return this.http.get<Expense[]>(`${this.apiUrl}/expenses`);
    }

    createExpense(expense: Expense): Observable<Expense> {
        return this.http.post<Expense>(`${this.apiUrl}/expenses`, expense);
    }

    deleteExpense(id: number): Observable<void> {
        return this.http.delete<void>(`${this.apiUrl}/expenses/${id}`);
    }

    getAdvances(): Observable<TeacherAdvance[]> {
        return this.http.get<TeacherAdvance[]>(`${this.apiUrl}/advances`);
    }

    createAdvance(advance: TeacherAdvance): Observable<TeacherAdvance> {
        return this.http.post<TeacherAdvance>(`${this.apiUrl}/advances`, advance);
    }

    deleteAdvance(id: number): Observable<void> {
        return this.http.delete<void>(`${this.apiUrl}/advances/${id}`);
    }
}
