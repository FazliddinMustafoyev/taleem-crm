import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { TeacherDto, CreateTeacherDto, UpdateTeacherDto } from '../models/teacher.model';

@Injectable({ providedIn: 'root' })
export class TeacherService {
    private url = `${environment.apiUrl}/Teachers`;

    constructor(private http: HttpClient) { }

    getAll(): Observable<TeacherDto[]> {
        return this.http.get<TeacherDto[]>(this.url);
    }

    getById(id: number): Observable<TeacherDto> {
        return this.http.get<TeacherDto>(`${this.url}/${id}`);
    }

    create(dto: CreateTeacherDto): Observable<TeacherDto> {
        return this.http.post<TeacherDto>(this.url, dto);
    }

    update(id: number, dto: UpdateTeacherDto): Observable<void> {
        return this.http.put<void>(`${this.url}/${id}`, dto);
    }

    delete(id: number): Observable<void> {
        return this.http.delete<void>(`${this.url}/${id}`);
    }

    getMonthlySalary(id: number, year: number, month: number): Observable<number> {
        return this.http.get<number>(`${this.url}/${id}/salary?year=${year}&month=${month}`);
    }

    getGroupCount(id: number): Observable<number> {
        return this.http.get<number>(`${this.url}/${id}/groups/count`);
    }

    getStudentCount(id: number): Observable<number> {
        return this.http.get<number>(`${this.url}/${id}/students/count`);
    }
}
