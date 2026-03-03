import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { StudentDto, CreateStudentDto, UpdateStudentDto } from '../models/student.model';

@Injectable({ providedIn: 'root' })
export class StudentService {
    private url = `${environment.apiUrl}/Students`;

    constructor(private http: HttpClient) { }

    getAll(): Observable<StudentDto[]> {
        return this.http.get<StudentDto[]>(this.url);
    }

    getById(id: number): Observable<StudentDto> {
        return this.http.get<StudentDto>(`${this.url}/${id}`);
    }

    create(dto: CreateStudentDto): Observable<StudentDto> {
        return this.http.post<StudentDto>(this.url, dto);
    }

    update(id: number, dto: UpdateStudentDto): Observable<void> {
        return this.http.put<void>(`${this.url}/${id}`, dto);
    }

    delete(id: number): Observable<void> {
        return this.http.delete<void>(`${this.url}/${id}`);
    }
}
