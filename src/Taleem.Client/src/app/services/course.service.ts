import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { CourseDto, CreateCourseDto, UpdateCourseDto } from '../models/course.model';

@Injectable({ providedIn: 'root' })
export class CourseService {
    private url = `${environment.apiUrl}/Courses`;

    constructor(private http: HttpClient) { }

    getAll(): Observable<CourseDto[]> {
        return this.http.get<CourseDto[]>(this.url);
    }

    getById(id: number): Observable<CourseDto> {
        return this.http.get<CourseDto>(`${this.url}/${id}`);
    }

    create(dto: CreateCourseDto): Observable<CourseDto> {
        return this.http.post<CourseDto>(this.url, dto);
    }

    update(id: number, dto: UpdateCourseDto): Observable<void> {
        return this.http.put<void>(`${this.url}/${id}`, dto);
    }

    delete(id: number): Observable<void> {
        return this.http.delete<void>(`${this.url}/${id}`);
    }
}
