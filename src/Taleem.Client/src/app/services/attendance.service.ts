import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { AttendanceDto, CreateAttendanceDto, BulkAttendanceDto } from '../models/attendance.model';

@Injectable({ providedIn: 'root' })
export class AttendanceService {
    private url = `${environment.apiUrl}/Attendances`;

    constructor(private http: HttpClient) { }

    getAll(): Observable<AttendanceDto[]> {
        return this.http.get<AttendanceDto[]>(this.url);
    }

    getByGroupId(groupId: number): Observable<AttendanceDto[]> {
        return this.http.get<AttendanceDto[]>(`${this.url}/group/${groupId}`);
    }

    getByStudentId(studentId: number): Observable<AttendanceDto[]> {
        return this.http.get<AttendanceDto[]>(`${this.url}/student/${studentId}`);
    }

    create(dto: CreateAttendanceDto): Observable<AttendanceDto> {
        return this.http.post<AttendanceDto>(this.url, dto);
    }

    bulkCreate(dto: BulkAttendanceDto): Observable<void> {
        return this.http.post<void>(`${this.url}/bulk`, dto);
    }

    delete(id: number): Observable<void> {
        return this.http.delete<void>(`${this.url}/${id}`);
    }
}
