import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { GroupDto, CreateGroupDto, UpdateGroupDto } from '../models/group.model';

@Injectable({ providedIn: 'root' })
export class GroupService {
    private url = `${environment.apiUrl}/Groups`;

    constructor(private http: HttpClient) { }

    getAll(): Observable<GroupDto[]> {
        return this.http.get<GroupDto[]>(this.url);
    }

    getById(id: number): Observable<GroupDto> {
        return this.http.get<GroupDto>(`${this.url}/${id}`);
    }

    create(dto: CreateGroupDto): Observable<GroupDto> {
        return this.http.post<GroupDto>(this.url, dto);
    }

    update(id: number, dto: UpdateGroupDto): Observable<void> {
        return this.http.put<void>(`${this.url}/${id}`, dto);
    }

    delete(id: number): Observable<void> {
        return this.http.delete<void>(`${this.url}/${id}`);
    }
}
