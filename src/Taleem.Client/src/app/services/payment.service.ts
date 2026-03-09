import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { PaymentDto, CreatePaymentDto, UpdatePaymentDto } from '../models/payment.model';

@Injectable({ providedIn: 'root' })
export class PaymentService {
    private url = `${environment.apiUrl}/Payments`;

    constructor(private http: HttpClient) { }

    getAll(): Observable<PaymentDto[]> {
        return this.http.get<PaymentDto[]>(this.url);
    }

    getById(id: number): Observable<PaymentDto> {
        return this.http.get<PaymentDto>(`${this.url}/${id}`);
    }

    getUnpaid(): Observable<PaymentDto[]> {
        return this.http.get<PaymentDto[]>(`${this.url}/unpaid`);
    }

    create(dto: CreatePaymentDto): Observable<PaymentDto> {
        return this.http.post<PaymentDto>(this.url, dto);
    }

    update(id: number, dto: UpdatePaymentDto): Observable<void> {
        return this.http.put<void>(`${this.url}/${id}`, dto);
    }

    delete(id: number): Observable<void> {
        return this.http.delete<void>(`${this.url}/${id}`);
    }

    sendReminders(): Observable<any> {
        return this.http.post<any>(`${this.url}/send-reminders`, {});
    }
}
